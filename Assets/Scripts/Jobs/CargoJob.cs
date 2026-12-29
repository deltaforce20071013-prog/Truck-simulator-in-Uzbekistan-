using UnityEngine;

namespace UzbekistanTruckSimulator.Jobs
{
    [CreateAssetMenu(fileName = "CargoJob", menuName = "Uzbekistan Truck Simulator/Cargo Job")]
    public sealed class CargoJob : ScriptableObject
    {
        [SerializeField] private string cargoName = "General cargo";
        [TextArea(2, 4)]
        [SerializeField] private string description = "Deliver the cargo to the marked depot.";
        [SerializeField, Min(1f)] private float payloadMassKg = 5000f;
        [SerializeField, Min(0)] private int rewardCredits = 2500;

        public string CargoName => cargoName;
        public string Description => description;
        public float PayloadMassKg => payloadMassKg;
        public int RewardCredits => rewardCredits;
    }
}
