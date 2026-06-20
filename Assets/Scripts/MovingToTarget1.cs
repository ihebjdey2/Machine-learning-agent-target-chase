using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class MovingToTarget1 : Agent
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

         if (distanceToTarget > 10f)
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
            AddReward(-1f);
            EndEpisode();
        }
    }
    public override void OnEpisodeBegin()
    {
        transform.localPosition =Vector3.zero;
        BoneTransform.localPosition = new Vector3(Random.Range(-14, 12), 0.3830001f, Random.Range(17, -19));
    }
}
