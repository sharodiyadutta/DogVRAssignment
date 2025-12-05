using UnityEngine;
using UnityEngine.AI;

public class DogFetchAI : MonoBehaviour
{
    public Transform stick;
    public Transform player; 
    public NavMeshAgent agent;

    private enum DogState { Idle, GoingToStick, Returning }
    private DogState state = DogState.Idle;

    public float stickDetectDistance = 20f;

    void Update()
    {
        if (stick == null) return;

        float distToStick = Vector3.Distance(transform.position, stick.position);

        if (state == DogState.GoingToStick)
            agent.SetDestination(stick.position);

        if (state == DogState.GoingToStick && distToStick < 1f)
        {
            state = DogState.Returning;
            agent.SetDestination(player.position);
        }

        if (state == DogState.Returning)
        {
            float distToPlayer = Vector3.Distance(transform.position, player.position);
            if (distToPlayer < 1.2f)
                state = DogState.Idle;
        }
    }

    public void StartFetch()
    {
        state = DogState.GoingToStick;
    }

    public void Bark()
    {
        var audio = GetComponent<AudioSource>();
        if (audio != null) audio.Play();
    }
}
