using UnityEngine;

namespace Game.FirstPersonMovement
{
    public static class MovementHelper
    {
        /// <summary>
        /// Accelerate a vector in a direction given speed and acceleration
        /// </summary>
        public static Vector3 Accelerate(Vector3 velocity, Vector3 wishDir, float wishSpeed, float accel)
        {
            float addSpeed, accelSpeed, currentSpeed;

            currentSpeed = Vector3.Dot(velocity, wishDir);
            addSpeed = wishSpeed - currentSpeed;

            if (addSpeed <= 0)
                return velocity;

            accelSpeed = accel * Time.unscaledDeltaTime * wishSpeed;

            if (accelSpeed > addSpeed)
                accelSpeed = addSpeed;

            velocity.x += accelSpeed * wishDir.x;
            velocity.z += accelSpeed * wishDir.z;

            return velocity;
        }

        /// <summary>
        /// Applies friction to a velocity vector
        /// </summary>
        public static Vector3 ApplyFriction(Vector3 velocity, float friction, float runDeacceleration, float t)
        {
            Vector3 vec = velocity;
            float speed;
            float newspeed;
            float control;
            float drop;

            vec.y = 0.0f;
            speed = vec.magnitude;
            drop = 0.0f;

            control = speed < runDeacceleration ? runDeacceleration : speed;
            drop = control * friction * Time.unscaledDeltaTime * t;

            newspeed = speed - drop;
            if(newspeed < 0)
                newspeed = 0;
            if(speed > 0)
                newspeed /= speed;

            velocity.x *= newspeed;
            velocity.z *= newspeed;

            return velocity;
        }

        /// <summary>
        /// Applies air control to a velocity vector
        /// </summary>
        public static Vector3 AirControl(Vector3 velocity, Vector3 wishDir, float airControl, float wishSpeed) {
            float zspeed;
            float speed;
            float dot;
            float k;

            if(Mathf.Abs(Input.GetAxis("Vertical")) < 0.001 || Mathf.Abs(wishSpeed) < 0.001)
                return velocity;
                
            zspeed = velocity.y;
            velocity.y = 0;

            speed = velocity.magnitude;
            velocity.Normalize();

            dot = Vector3.Dot(velocity, wishDir);
            k = 32;
            k *= airControl * dot * dot * Time.unscaledDeltaTime;

            if (dot > 0)
            {
                velocity.x = velocity.x * speed + wishDir.x * k;
                velocity.y = velocity.y * speed + wishDir.y * k;
                velocity.z = velocity.z * speed + wishDir.z * k;

                velocity = velocity.normalized;
            }

            velocity.x *= speed;
            velocity.y = zspeed;
            velocity.z *= speed;

            return velocity;
        }
    }
}