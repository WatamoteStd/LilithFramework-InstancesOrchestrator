
using System.Collections.Concurrent;
using System.Diagnostics;
using Orchestrator.Contracts;
using Orchestrator.Data;
using Orchestrator.Data.Instances;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

namespace Orchestrator.Managers;

public sealed class InstanceManager : IInstanceManager
{

    [DllImport("libc", SetLastError = true)]
    private static extern int kill(int pid, int sig);
    private const int SIGTERM = 15;

    private readonly LaunchProfile _launchProfile;
    private readonly IPortManager _portManager;
    private readonly ConcurrentDictionary<Guid, InstanceSlot> _matchToSlot = new();
    
    public InstanceManager(LaunchProfile profile, IPortManager portManager)
    {
        _launchProfile = profile;
        _portManager = portManager;
    }

    public bool TryExecuteInstance(Guid matchId, out ushort newPort)
    {
        newPort = 1;

        if(_matchToSlot.ContainsKey(matchId)) return false;
        
        if(_launchProfile.WorkingDirectory == string.Empty || !File.Exists(_launchProfile.ExecutablePath)
            || !Directory.Exists(_launchProfile.WorkingDirectory)) return false;
        
        if(!_portManager.TryGetPort(out var portSlot)) return false;

        string[] args = new string[_launchProfile.Arguments.Length];
        Array.Copy(_launchProfile.Arguments, args, args.Length);
        
        for(int i = 0; i < args.Length; i++)
        {
            if(args[i] == "{port}")
            {
                args[i] = portSlot!.Port.ToString();
            }
        }

        LaunchProfile profile = _launchProfile with { Arguments = args };

        ProcessStartInfo info = new ProcessStartInfo();
        info.UseShellExecute = false;
        info.FileName = profile.ExecutablePath;
        info.WorkingDirectory = profile.WorkingDirectory;

        foreach(var arg in profile.Arguments)
        {
            info.ArgumentList.Add(arg);
        }
        
        Process process = new Process();
        process.StartInfo = info;
        process.EnableRaisingEvents = true;

        try
        {
            
            if(!process.Start())
            {
                _portManager.ReturnPort(portSlot!.Port);
                return false;
            }

        }
        catch (Exception)
        {
            _portManager.ReturnPort(portSlot!.Port);
            return false;
        }

        InstanceSlot instance = new InstanceSlot(
            matchId,
            portSlot!.Port,
            profile,
            process
        );
        instance.ChangeState(InstanceState.Running);

        if(!_matchToSlot.TryAdd(matchId, instance))
        {
            process.Kill();
            _portManager.ReturnPort(portSlot.Port);
            return false;
        }

        process.Exited += (a, b) => HandleInstanceExited(matchId);
        if (process.HasExited) HandleInstanceExited(matchId);

        newPort = portSlot.Port;
        return true;
        

    }

    private void HandleInstanceExited(Guid matchId)
    {
        
        if(!_matchToSlot.TryRemove(matchId, out var instance))
        {
            return;
        }
        InstanceState state = instance.PlatformProcess.ExitCode is 0 or 143 or 137 ? InstanceState.Stopped : InstanceState.Failed;
        instance.ChangeState(state);
        _portManager.ReturnPort(instance.Port);

        Console.WriteLine($"[InstanceManager | Cleanup] MatchId: {matchId} process sussefully closed.)");
        Console.WriteLine($"[InstanceManager | Cleanup] Status: {state.ToString()}");
        // TODO LOCAL LOGS (EXIT OCDE, TIME, MATCH ID)
        instance.PlatformProcess.Dispose();
    }

    public async Task<bool> StopInstanceAsync(Guid matchId, StopMode mode)
    {
        
        if(!_matchToSlot.TryGetValue(matchId, out var instance)) return false;
        if(instance.State is InstanceState.Stopping or InstanceState.Stopped or InstanceState.Failed) return false;

        try
        {
            if(instance.PlatformProcess.HasExited) return true;
        }
        catch(ObjectDisposedException )
        {
            return true;
        }

        instance.ChangeState(InstanceState.Stopping);

        if(mode == StopMode.Force)
        {
            try
            {
                instance.PlatformProcess.Kill(entireProcessTree: true);
                bool exited = await Task.Run(() => instance.PlatformProcess.WaitForExit(instance.Profile.SoftStopTimeoutMs));

                if(!exited) instance.ChangeState(InstanceState.Running);

                return exited;
            }
            catch(Exception e)
            {
                Console.WriteLine($"[InstanceManager] Exception when --force kill process. Error:{e.Message}");
                Console.WriteLine($"[InstanceManager] Instance State:{instance.State.ToString()}");

                if(_matchToSlot.TryGetValue(matchId, out _))
                {
                    instance.ChangeState(InstanceState.Running);
                    return false;
                }
                return true;
            }
        } 
        else
        {
            try
            {
                var response = kill(instance.PlatformProcess.Id, SIGTERM);
                if(response == -1)
                {
                    Console.WriteLine($"[InstanceManager] Can't --soft kill process, trying --force.");
                    if(instance.PlatformProcess.HasExited) return true;

                    instance.PlatformProcess.Kill(entireProcessTree:true);
                    bool exited = await Task.Run(() => instance.PlatformProcess.WaitForExit(instance.Profile.SoftStopTimeoutMs));

                    if(!exited) instance.ChangeState(InstanceState.Running);

                    return exited;
                    
                }
                else
                {
                    bool exited = await Task.Run(() => instance.PlatformProcess.WaitForExit(instance.Profile.SoftStopTimeoutMs));
                    if(!exited)
                    {
                        instance.PlatformProcess.Kill(entireProcessTree: true);
                        exited = await Task.Run(() => instance.PlatformProcess.WaitForExit(instance.Profile.SoftStopTimeoutMs));
                    }
                    if(!exited) instance.ChangeState(InstanceState.Running);
                    return exited;
                }

            }
            catch(Exception e)
            {
                Console.WriteLine($"[InstanceManager] Can't --soft kill process. Error:{e.Message}");
                if(_matchToSlot.TryGetValue(matchId, out _))
                {
                    instance.ChangeState(InstanceState.Running);
                    return false;
                }
                return true;
            }
        }

    }


}