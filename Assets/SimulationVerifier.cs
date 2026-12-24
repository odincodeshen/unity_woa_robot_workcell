using UnityEngine;
using System;
using System.IO;
[Serializable]
public class VerificationReport
{
    public string utc, unity, os, cpu, gpu, applicationVersion, processArchitecture, osArchitecture, result, reason;
    public string nativeHostArchitecture;
    public bool released, fell, groundContact, settled;
    public float duration;
}
public class SimulationVerifier : MonoBehaviour
{
    [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool IsWow64Process2(System.IntPtr process, out ushort processMachine, out ushort nativeMachine);
    public static SimulationVerifier Instance;
    VerificationReport report;
    Rigidbody cargo;
    float started, releaseY, stable;
    bool running, released, fell, contact;
    void Awake()
    {
        Instance = this;
    }

    // utc is the start time; the report stays in memory until completion.
    public void Begin(Rigidbody body)
    {
        cargo = body;
        started = Time.realtimeSinceStartup;
        running = true;
        released = fell = contact = false;
        stable = 0;
        report = new VerificationReport { utc = DateTime.UtcNow.ToString("o"), unity = Application.unityVersion, os = SystemInfo.operatingSystem, cpu = SystemInfo.processorType, gpu = SystemInfo.graphicsDeviceName, applicationVersion = Application.version, processArchitecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(), osArchitecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString() };
    }

    public void Released()
    {
        released = true;
        releaseY = cargo.position.y;
    }

    public void Contact()
    {
        if (released)
            contact = true;
    }

    void Update()
    {
        if (!running)
            return;
        if (released)
        {
            if (cargo.position.y < releaseY - .015f)
                fell = true;
            if (contact && cargo.linearVelocity.magnitude < .08f)
                stable += Time.deltaTime;
            else
                stable = 0;
        }
        if (Time.realtimeSinceStartup - started > 60)
            Complete(false, "Timeout after 60 seconds");
    }

    public bool Complete(bool positionOk, string reason)
    {
        if (!running)
            return false;
        running = false;
        bool ok = positionOk && released && fell && contact && stable > .3f;
        report.released = released;
        report.fell = fell;
        report.groundContact = contact;
        report.settled = stable > .3f;
        report.duration = Time.realtimeSinceStartup - started;
        report.result = ok ? "PASS" : "FAIL";
        report.reason = ok ? "Transfer, gravity, floor contact and settling verified" : reason;
        ushort pm, nm;
        report.nativeHostArchitecture = IsWow64Process2(System.Diagnostics.Process.GetCurrentProcess().Handle, out pm, out nm) ? "Windows native machine: 0x" + nm.ToString("X4") + ", process machine: 0x" + pm.ToString("X4") : "Unknown";
        string path = Path.Combine(Application.persistentDataPath, "verification-report.json");
        // Every terminal result overwrites the same report file.
        File.WriteAllText(path, JsonUtility.ToJson(report, true));
        Debug.Log("VERIFICATION_" + report.result + " report=" + path);
        if (Array.IndexOf(Environment.GetCommandLineArgs(), "-selftest") >= 0)
            Application.Quit(ok ? 0 : 1);
        return ok;
    }

    // Reset cancels an active verification before resetting the cargo.
    public void Cancel()
    {
        if (running)
            Complete(false, "Cancelled by reset");
    }
}
public class CargoContact : MonoBehaviour
{
    void OnCollisionStay(Collision c)
    {
        if (c.gameObject.name == "Floor")
            SimulationVerifier.Instance?.Contact();
    }
}


