using UnityEngine;
public class Workcell : MonoBehaviour
{
    Vector3 cargoStart = new Vector3(2, .2f, 0);
    Transform green;
    Transform upper, lower, fingerL, fingerR;
    Rigidbody cargo;
    Vector3 tip;
    Vector3 pick = new Vector3(2, .2f, 0), drop = new Vector3(-2f, .2f, -1.5f);
    int step = -1;
    float elapsed;
    bool held;
    Font font;
    string status = "Ready: press Run verification";
    bool test;
    string[] names =
    {
        "Approach cargo",
        "Lower to cargo",
        "Close gripper",
        "Lift cargo",
        "Move to destination",
        "Lower cargo",
        "Release cargo",
        "Retract and verify"
    };
    GameObject Box(string n, Vector3 p, Vector3 scale, Color c)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = n;
        g.transform.position = p;
        g.transform.localScale = scale;
        var m = new Material(Resources.Load<Shader>("RobotSurface"));
        m.color = c;
        g.GetComponent<Renderer>().material = m;
        return g;
    }

    // Create the visual workcell when the scene starts.
    void Start()
    {
        gameObject.AddComponent<SimulationVerifier>();
        font = Font.CreateDynamicFontFromOSFont("Microsoft JhengHei", 16);
        Application.targetFrameRate = 60;
        Box("Floor", new Vector3(0, -.15f, 0), new Vector3(10, .3f, 8), new Color(.18f, .22f, .28f));
        Box("Base", new Vector3(0, .25f, 0), new Vector3(.7f, .5f, .7f), Color.gray);
        upper = Box("Upper arm", Vector3.zero, Vector3.one, new Color(1, .55f, .08f)).transform;
        lower = Box("Forearm", Vector3.zero, Vector3.one, new Color(1, .7f, .15f)).transform;
        Destroy(upper.GetComponent<Collider>());
        Destroy(lower.GetComponent<Collider>());
        fingerL = Box("Left finger", Vector3.zero, new Vector3(.08f, .4f, .2f), Color.white).transform;
        fingerR = Box("Right finger", Vector3.zero, new Vector3(.08f, .4f, .2f), Color.white).transform;
        Destroy(fingerL.GetComponent<Collider>());
        Destroy(fingerR.GetComponent<Collider>());
        green = Box("Destination", new Vector3(drop.x, .01f, drop.z), new Vector3(1.2f, .02f, 1.2f), Color.green).transform;
        cargo = Box("Cargo", pick, Vector3.one * .35f, Color.cyan).AddComponent<Rigidbody>();
        cargo.gameObject.AddComponent<CargoContact>();
        ResetDemo();
        test = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-selftest") >= 0;
        if (test)
            Begin();
        Debug.Log("WORKCELL_READY_V4");
    }

    void ResetDemo()
    {
        SimulationVerifier.Instance?.Cancel();
        step = -1;
        held = false;
        cargo.isKinematic = true;
        cargo.position = cargoStart;
        cargo.rotation = Quaternion.identity;
        cargo.isKinematic = false;
        tip = new Vector3(1, 2, 0);
        status = "Ready: adjust positions, then start.";
    }

    // Reset before initializing a new verification and transfer.
    void Begin()
    {
        ResetDemo();
        pick = cargoStart;
        SimulationVerifier.Instance.Begin(cargo);
        step = 0;
        elapsed = 0;
    }

    void Segment(Transform t, Vector3 a, Vector3 b)
    {
        t.position = (a + b) * .5f;
        t.up = (b - a).normalized;
        t.localScale = new Vector3(.18f, Vector3.Distance(a, b), .18f);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
        if (step >= 0)
        {
            elapsed += Time.deltaTime;
            status = (step + 1) + " / 8:" + names[step];
            Vector3 goal = pick + Vector3.up * .3f;
            if (step == 0 || step == 3)
                goal = pick + Vector3.up * 1.5f;
            if (step == 4 || step == 7)
                goal = drop + Vector3.up * 1.5f;
            if (step == 5 || step == 6)
                goal = drop + Vector3.up * .6f;
            tip = Vector3.MoveTowards(tip, goal, Time.deltaTime * 1.4f);
            if (Vector3.Distance(tip, goal) < .01f)
            {
                if (step == 2 && !held)
                {
                    if (Vector3.Distance(tip - Vector3.up * .3f, cargo.position) > .15f)
                    {
                        status = "Failed: cargo outside grasp range";
                        step = -1;
                        SimulationVerifier.Instance.Complete(false, status);
                        return;
                    }
                    held = true;
                    cargo.isKinematic = true;
                }
                if (step == 6 && held)
                {
                    held = false;
                    cargo.isKinematic = false;
                    SimulationVerifier.Instance.Released();
                }
                if (elapsed > 1.4f)
                {
                    if (step == 7)
                    {
                        bool ok = Vector2.Distance(new Vector2(cargo.position.x, cargo.position.z), new Vector2(drop.x, drop.z)) < .4f && cargo.position.y > .1f && cargo.position.y < .4f;
                        ok = SimulationVerifier.Instance.Complete(ok, "Placement or physics check failed");
                        status = ok ? "Success: cargo placed in green zone" : "Failed: cargo outside green zone";
                        Debug.Log(ok ? "WORKCELL_TEST_PASS" : "WORKCELL_TEST_FAIL");
                        step = -1;
                    }
                    else
                    {
                        step++;
                        elapsed = 0;
                    }
                }
            }
            else
                elapsed = 0;
        }
        // While held, position is assigned by script rather than gravity.
        if (held)
            cargo.position = tip - Vector3.up * .3f;
        // Analytic two-link IK, elbow-up solution. Visual joints are kinematic.
        Vector3 baseP = new Vector3(0, .5f, 0), delta = tip - baseP;
        float dist = Mathf.Clamp(delta.magnitude, .01f, 3.59f);
        if (delta.magnitude > 3.59f)
        {
            tip = baseP + delta.normalized * 3.59f;
            delta = tip - baseP;
        }
        Vector3 dir = delta.normalized;
        Vector3 bend = Vector3.ProjectOnPlane(Vector3.up, dir).normalized;
        Vector3 elbow = baseP + dir * dist * .5f + bend * Mathf.Sqrt(1.8f * 1.8f - dist * dist * .25f);
        Segment(upper, baseP, elbow);
        Segment(lower, elbow, tip);
        float gap = held ? .21f : .35f;
        fingerL.position = tip + Vector3.left * gap - Vector3.up * .15f;
        fingerR.position = tip + Vector3.right * gap - Vector3.up * .15f;
    }

    Vector3 PositionControl(string label, Vector3 value, float y)
    {
        GUI.Label(new Rect(30, y, 410, 23), label + "   X: " + value.x.ToString("F2") + "   Z: " + value.z.ToString("F2"));
        GUI.Label(new Rect(30, y + 25, 20, 20), "X");
        value.x = GUI.HorizontalSlider(new Rect(55, y + 30, 160, 20), value.x, -2.2f, 2.2f);
        GUI.Label(new Rect(230, y + 25, 20, 20), "Z");
        value.z = GUI.HorizontalSlider(new Rect(255, y + 30, 160, 20), value.z, -2.2f, 2.2f);
        return value;
    }

    void OnGUI()
    {
        GUI.skin.font = font;
        GUI.Box(new Rect(15, 15, 460, 360), "Robot Transfer Workcell V4");
        GUI.Label(new Rect(30, 45, 425, 40), status);
        GUI.enabled = step < 0;
        if (GUI.Button(new Rect(30, 85, 190, 35), "Run verification"))
            Begin();
        GUI.enabled = true;
        if (GUI.Button(new Rect(235, 85, 190, 35), "Reset"))
            ResetDemo();
        GUI.enabled = step < 0;
        drop = PositionControl("Green: destination", drop, 135);
        Vector3 next = PositionControl("Blue: cargo start position", cargoStart, 205);
        if (next != cargoStart)
        {
            cargoStart = next;
            cargo.isKinematic = true;
            cargo.position = cargoStart;
            cargo.rotation = Quaternion.identity;
            cargo.isKinematic = false;
        }
        green.position = new Vector3(drop.x, .01f, drop.z);
        GUI.enabled = true;
        GUI.Label(new Rect(30, 275, 420, 80), "Positions are locked during transfer. X/Z are floor axes.\nThe arm picks BLUE cargo and places it in the GREEN zone.\nReset restores cargo to its configured start position.\nKinematic IK + scripted grip. Esc: quit.");
    }
}



