using UnityEngine;
using SeungHoon.Core;

namespace SeungHoon.Controller
{
    /// <summary>
    /// Controller script to control the car.
    /// </summary>
    [RequireComponent(typeof(Car))]
    public class CarController : MonoBehaviour
    {
        [SerializeField]
        private float m_maxSpeed;
        public float MaxSpeed { get { return m_maxSpeed; } private set { m_maxSpeed = value; } }

        [SerializeField]
        private float m_minSpeed;
        public float MinSpeed { get { return m_minSpeed; } private set { m_minSpeed = value; } }

        /// <summary>
        /// Accelerate a car.
        /// </summary>
        /// <param name="degree">0.0 <= value <= 1.0</param>
        public void Accelerate(float degree)
        {
            Car.Instance.SetThrottle(degree);
        }

        /// <summary>
        /// Decelerate a car.
        /// </summary>
        /// <param name="degree">0.0 <= value <= 1.0</param>
        public void Decelerate(float degree)
        {
            Car.Instance.SetBrakes(degree);
        }

        public void Stop()
        {
            if(Managers.Instance.Experiment.IsPaused)
            {
                return;
            }
            else
            {
                if (Car.Instance.GetSpeed() >= 0.1F)
                {
                    Decelerate(1.0F);
                }
            }
        }
    }

}
