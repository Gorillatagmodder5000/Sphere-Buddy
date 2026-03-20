using BepInEx;
using UnityEngine;
using GorillaLocomotion;

[BepInPlugin("com.luke.spherebuddy", "spherebuddy", "1.0")]
public class SphereBuddy : BaseUnityPlugin
{
    private GameObject sphere;
    private bool created = false;

    private bool followingBehind = false; // is it behind you or in your hand
    private bool lastButtonState = false;

    public float lerpSpeed = 8f;
    public Vector3 followOffset = new Vector3(0, 0, -0.5f); // 0.5m behind player

    void Update()
    {
        if (!created && GTPlayer.Instance != null)
        {
            CreateSphere(GTPlayer.Instance);
            created = true;
        }
        if (!created) return;

        bool pressed = ControllerInputPoller.instance.rightControllerPrimaryButton;

        // Toggle follow/back to hand
        if (pressed && !lastButtonState)
        {
            followingBehind = !followingBehind;
        }

        lastButtonState = pressed;

        UpdateSpherePosition();
    }

    private void UpdateSpherePosition()
    {
        Transform hand = GTPlayer.Instance.RightHand.controllerTransform;
        Vector3 targetPos;
        Quaternion targetRot;

        if (followingBehind)
        {
            // Position behind the player
            Vector3 forward = GTPlayer.Instance.transform.forward;
            targetPos = GTPlayer.Instance.transform.position + forward * followOffset.z + Vector3.up * followOffset.y;
            targetRot = Quaternion.LookRotation(GTPlayer.Instance.transform.position - targetPos); // looks at player
        }
        else
        {
            // Back in hand
            targetPos = hand.position;
            targetRot = hand.rotation;
        }

        // Smooth movement
        sphere.transform.position = Vector3.Lerp(sphere.transform.position, targetPos, Time.deltaTime * lerpSpeed);
        sphere.transform.rotation = Quaternion.Lerp(sphere.transform.rotation, targetRot, Time.deltaTime * lerpSpeed);
    }

    private void CreateSphere(GTPlayer player)
    {
        sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.name = "sphere buddy";

        // Parent to hand initially
        sphere.transform.SetParent(player.RightHand.controllerTransform);
        sphere.transform.localPosition = Vector3.zero;
        sphere.transform.localRotation = Quaternion.identity;
        sphere.transform.localScale = new Vector3(0.08f, 0.08f, 0.08f);

        Destroy(sphere.GetComponent<Rigidbody>());
        Destroy(sphere.GetComponent<Collider>());

        var rend = sphere.GetComponent<Renderer>();
        rend.material.shader = Shader.Find("GorillaTag/UberShader");
        rend.material.color = Color.cyan;
        rend.material.EnableKeyword("_EMISSION");
        rend.material.SetColor("_EmissionColor", Color.cyan * 2f);

        // Optional light
        Light light = sphere.AddComponent<Light>();
        light.color = Color.white;
        light.intensity = 2f;
        light.range = 0.5f;
    }
}