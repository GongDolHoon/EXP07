using UnityEngine;

namespace SeungHoon.Core
{
    interface IManager
    {
        /// <summary>
        /// Manager 초기화에 호출할 함수 인터페이스
        /// </summary>
        public void InitManager();

        /// <summary>
        /// 매 프레임마다 Manager를 호출하는 함수 인터페이스
        /// </summary>
        public void UpdateManager();
    }
}