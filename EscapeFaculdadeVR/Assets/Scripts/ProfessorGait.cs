using UnityEngine;

public sealed class ProfessorGait : MonoBehaviour
{
    [SerializeField] private Transform[] thighs;
    [SerializeField] private Transform[] shins;
    [SerializeField] private Transform[] upperArms;

    private Quaternion[] restThighs;
    private Quaternion[] restShins;
    private Quaternion[] restArms;
    private Vector3[] thighAxes;
    private Vector3[] shinAxes;
    private Vector3[] armAxes;
    private float phase;
    private float blend;
    private bool stepped;

    private void Awake()
    {
        (restThighs, thighAxes) = ReadRestPose(thighs);
        (restShins, shinAxes) = ReadRestPose(shins);
        (restArms, armAxes) = ReadRestPose(upperArms);
    }

    private (Quaternion[], Vector3[]) ReadRestPose(Transform[] bones)
    {
        var rotations = new Quaternion[bones.Length];
        var axes = new Vector3[bones.Length];
        for (int i = 0; i < bones.Length; i++)
        {
            rotations[i] = bones[i].localRotation;
            axes[i] = bones[i].InverseTransformDirection(transform.right);
        }

        return (rotations, axes);
    }

    public void Advance(float distance)
    {
        phase = Mathf.Repeat(phase + distance * Mathf.PI / .64f, 2f * Mathf.PI);
        stepped = true;
    }

    private void LateUpdate()
    {
        if (Time.deltaTime <= 0f)
            return;

        blend = Mathf.MoveTowards(blend, stepped ? 1f : 0f, Time.deltaTime * 7f);
        stepped = false;
        for (int i = 0; i < thighs.Length; i++)
        {
            float stride = Mathf.Sin(phase + i * Mathf.PI);
            thighs[i].localRotation = restThighs[i] * Quaternion.AngleAxis(22f * stride * blend, thighAxes[i]);
            shins[i].localRotation = restShins[i] * Quaternion.AngleAxis(28f * Mathf.Max(0f, -stride) * blend, shinAxes[i]);
            upperArms[i].localRotation = restArms[i] * Quaternion.AngleAxis(-15f * stride * blend, armAxes[i]);
        }
    }
}
