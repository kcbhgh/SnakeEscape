using System.Collections;
using UnityEngine;

public class ToggleStriking : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Timing Settings")]
    [SerializeField] private float minInterval = 1.8f;
    [SerializeField] private float maxInterval = 2.5f;

    [Header("Offset Settings")]
    [SerializeField] private bool randomizeOnStart = true;
    [SerializeField] private float maxStartDelay = 2.0f;

    private readonly int strikingHash = Animator.StringToHash("striking");

    private void Start()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        // Desync the idle sway immediately
        animator.Play("IdleSnake", 0, Random.Range(0f, 1f));

        StartCoroutine(ToggleRoutine());
    }

    //private IEnumerator ToggleRoutine()
    //{
    //    if (randomizeOnStart)
    //    {
    //        yield return new WaitForSeconds(Random.Range(0f, maxStartDelay));
    //    }

    //    WaitForSeconds pulse = new WaitForSeconds(0.1f);

    //    while (true)
    //    {
    //        // Randomize the wait on every loop so they never sync back up
    //        float waitTime = Random.Range(minInterval, maxInterval);
    //        yield return new WaitForSeconds(waitTime);

    //        animator.SetBool(strikingHash, true);
    //        yield return pulse;
    //        animator.SetBool(strikingHash, false);
    //    }
    //}
    private IEnumerator ToggleRoutine()
    {
        WaitForSeconds pulse = new WaitForSeconds(0.1f);

        while (true)
        {
            // This already desyncs them before the very first strike
            float waitTime = Random.Range(minInterval, maxInterval);
            yield return new WaitForSeconds(waitTime);

            animator.SetBool(strikingHash, true);
            yield return pulse;
            animator.SetBool(strikingHash, false);
        }
    }

}
