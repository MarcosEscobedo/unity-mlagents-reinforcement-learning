using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class HorrorAgent : Agent
{
    public Transform goal;
    public Transform monster;

    public float speed = 4f;
    public float actionSmooth = 0.15f;

    private Rigidbody rb;
    private Vector3 smoothMovement = Vector3.zero;

    private const float areaMin = -20f;
    private const float areaMax = 20f;
    private const float minSeparation = 10f;

    private const float agentY = 1.0f;
    private const float monsterY = 1.0f;
    private const float goalY = 1.35f;

    private float stuckTimer = 0f;
    private Vector3 lastPosition;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();

        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.freezeRotation = true;
    }

    public LayerMask obstacleLayer;
    public float spawnCheckRadius = 1.2f;

    public override void OnEpisodeBegin()
    {
        stuckTimer = 0f;
        lastPosition = transform.position;

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        smoothMovement = Vector3.zero;

        Vector3 agentPos = RandomSafePos(agentY);
        Vector3 goalPos = RandomSafePos(goalY);
        Vector3 monsterPos = RandomSafePos(monsterY);

        int safety = 0;
        while (
            (Vector3.Distance(agentPos, goalPos) < minSeparation ||
             Vector3.Distance(agentPos, monsterPos) < minSeparation ||
             Vector3.Distance(goalPos, monsterPos) < minSeparation) &&
            safety < 500
        )
        {
            agentPos = RandomSafePos(agentY);
            goalPos = RandomSafePos(goalY);
            monsterPos = RandomSafePos(monsterY);
            safety++;
        }

        transform.localPosition = agentPos;
        goal.localPosition = goalPos;
        monster.localPosition = monsterPos;

        MonsterChase chase = monster.GetComponent<MonsterChase>();
        if (chase != null)
        {
            // Por ahora no necesitas nada aquí
        }
    }

    private Vector3 RandomSafePos(float y)
    {
        for (int i = 0; i < 200; i++)
        {
            Vector3 pos = new Vector3(
                Random.Range(areaMin, areaMax),
                y,
                Random.Range(areaMin, areaMax)
            );

            if (!Physics.CheckSphere(pos, spawnCheckRadius, obstacleLayer))
            {
                return pos;
            }
        }

        return Vector3.zero;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        Vector3 goalRelative = goal.localPosition - transform.localPosition;
        Vector3 monsterRelative = monster.localPosition - transform.localPosition;

        sensor.AddObservation(goalRelative.x);
        sensor.AddObservation(goalRelative.z);

        sensor.AddObservation(monsterRelative.x);
        sensor.AddObservation(monsterRelative.z);

        sensor.AddObservation(smoothMovement.x);
        sensor.AddObservation(smoothMovement.z);

        sensor.AddObservation(Vector3.Distance(transform.position, monster.position) / 40f);

        Vector3 directionToGoal = (goal.position - transform.position).normalized;
        float lookingAtGoal = Vector3.Dot(transform.forward, directionToGoal);

        sensor.AddObservation(lookingAtGoal);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            AddReward(-0.03f);
            rb.velocity = Vector3.zero;
            smoothMovement *= 0.3f;
        }

        if (collision.gameObject.CompareTag("Monster"))
        {
            AddReward(-1.0f);
            EndEpisode();
        }
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            float distMonster = Vector3.Distance(transform.position, monster.position);

            AddReward(-0.002f);

            if (distMonster < 6.0f)
            {
                AddReward(-0.02f);
            }
        }
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float oldDistGoal = Vector3.Distance(transform.localPosition, goal.localPosition);
        float oldDistMonster = Vector3.Distance(transform.localPosition, monster.localPosition);

        float moveX = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float moveZ = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);

        Vector3 rawMovement = new Vector3(moveX, 0f, moveZ);

        if (rawMovement.magnitude > 1f)
        {
            rawMovement.Normalize();
        }

        if (rawMovement.magnitude < 0.15f)
        {
            rawMovement = Vector3.zero;
        }

        smoothMovement = Vector3.Lerp(
            smoothMovement,
            rawMovement,
            actionSmooth
        );


        Vector3 newPosition = rb.position + smoothMovement * speed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);

        if (smoothMovement.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(smoothMovement, Vector3.up);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    10f * Time.fixedDeltaTime
                )
            );
        }

        float newDistGoal = Vector3.Distance(transform.localPosition, goal.localPosition);
        float newDistMonster = Vector3.Distance(transform.localPosition, monster.localPosition);

        Vector3 directionToGoal = (goal.position - transform.position).normalized;
        float lookingAtGoal = Vector3.Dot(transform.forward, directionToGoal);

        AddReward(-0.001f);

        if (newDistGoal < oldDistGoal)
            AddReward(0.03f);
        else
            AddReward(-0.003f);

        if (newDistMonster > 6.0f && lookingAtGoal > 0.7f)
        {
            AddReward(0.002f);
        }

        if (newDistGoal < 2.5f)
        {
            AddReward(1.0f);
            EndEpisode();
        }

        if (newDistMonster < 6.0f)
        {
            if (newDistMonster > oldDistMonster)
                AddReward(0.02f);
            else
                AddReward(-0.02f);
        }

        if (newDistMonster < 4.0f)
        {
            AddReward(-0.03f);
        }

        if (newDistMonster < 2.5f)
        {
            AddReward(-0.08f);
        }

        if (newDistMonster < 1.2f)
        {
            AddReward(-1.0f);
            EndEpisode();
        }

        Vector3 p = transform.localPosition;
        float movedDistance = Vector3.Distance(transform.position, lastPosition);

        if (movedDistance < 0.03f)
        {
            stuckTimer += Time.fixedDeltaTime;
            AddReward(-0.001f);
        }
        else
        {
            stuckTimer = 0f;
        }

        if (stuckTimer > 1.0f)
        {
            AddReward(-0.05f);
        }

        lastPosition = transform.position;

        float edgePenaltyX = Mathf.InverseLerp(16f, 20f, Mathf.Abs(p.x));
        float edgePenaltyZ = Mathf.InverseLerp(16f, 20f, Mathf.Abs(p.z));
        float edgePenalty = Mathf.Max(edgePenaltyX, edgePenaltyZ);

        AddReward(-0.01f * edgePenalty);

        if (Mathf.Abs(p.x) > 18.5f && Mathf.Abs(p.z) > 18.5f)
        {
            AddReward(-0.05f);
        }

        if (Mathf.Abs(p.x) < 14f && Mathf.Abs(p.z) < 14f)
        {
            AddReward(0.001f);
        }

        if (Mathf.Abs(p.x) > 20f || Mathf.Abs(p.z) > 20f)
        {
            AddReward(-0.2f);
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.ContinuousActions;
        actions[0] = Input.GetAxisRaw("Horizontal");
        actions[1] = Input.GetAxisRaw("Vertical");
    }
}
