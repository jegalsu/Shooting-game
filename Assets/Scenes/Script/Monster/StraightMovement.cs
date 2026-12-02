using UnityEngine;

public class StraightMovement : Monster
{
    protected override void Update()
    {
        base.Update();

        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );
    }
}