using UnityEngine;

public class RevealTrigger : MonoBehaviour
{

    [SerializeField] private GameObject revealCam;

    private void Start()
    {
        revealCam.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            revealCam.SetActive(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            revealCam.SetActive(false);
    }
}
