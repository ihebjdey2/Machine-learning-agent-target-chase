using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class MovingToTarget : Agent
{
    [SerializeField] private Transform BoneTransform;
    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);
        sensor.AddObservation(BoneTransform.localPosition);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float moveX = actions.ContinuousActions[0];
        float moveZ = actions.ContinuousActions[1];
        float movespeed = 3f;
        transform.position += new Vector3(moveX, 0, moveZ)*Time.deltaTime*movespeed;
        float distanceToTarget = Vector3.Distance(transform.localPosition, BoneTransform.localPosition);
        if (distanceToTarget < 1.5f)
        {
            SetReward(1f); // Positive reward for reaching the target
            EndEpisode();
        }
        else if (distanceToTarget > 10f)
        {
            // Penalize if the sheep gets too far from the target
            SetReward(-0.1f);
        }
        //AddReward(-0.001f);
    }

    //public override void Heuristic(in ActionBuffers actionsOut)
    //{
    //    ActionSegment<float> continuosActions = actionsOut.ContinuousActions;
    //    continuosActions[0] = Input.GetAxis("Horizontal");
    //    continuosActions[1] = Input.GetAxis("Vertical");
    //}

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "reward")
        {
            Debug.Log("Touched the bone");
            AddReward(+5f);
            EndEpisode();
        }
        else if(collision.gameObject.tag == "wall")
        {
            Debug.Log("Touched the wall");
            AddReward(-1f);
            EndEpisode();
        }
    }
    public override void OnEpisodeBegin()
    {
        transform.localPosition =new Vector3(64.3f, 3.626f, 60.88f);
        BoneTransform.localPosition = new Vector3(Random.Range(57.55f, 65), 3.66f, Random.Range(59.63f, 67));

    }
}
