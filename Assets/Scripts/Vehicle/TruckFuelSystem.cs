using System;
using UnityEngine;

namespace UzbekistanTruckSimulator.Vehicle
{
    [DisallowMultipleComponent]
    public sealed class TruckFuelSystem : MonoBehaviour
    {
        private const string BalanceKey = "UzbekistanTruckSimulator.Credits";

        [SerializeField] private TruckDrivetrain drivetrain;
        [SerializeField, Min(20f)] private float tankCapacityLitres = 600f;
        [SerializeField, Min(0f)] private float startingFuelLitres = 420f;
        [SerializeField, Min(0f)] private float idleConsumptionLitresPerHour = 2.2f;
        [SerializeField, Min(0f)] private float fullLoadConsumptionLitresPerHour = 38f;

        private float fuelLitres;
        private bool insideFuelStation;
        private int fuelPricePerLitre = 12;

        public float FuelLitres => fuelLitres;
        public float TankCapacityLitres => tankCapacityLitres;
        public float FuelFraction => tankCapacityLitres <= 0f ? 0f :
            Mathf.Clamp01(fuelLitres / tankCapacityLitres);
        public bool IsInsideFuelStation => insideFuelStation;
        public event Action<float> FuelChanged;

        private void Awake()
        {
            if (drivetrain == null) drivetrain = GetComponent<TruckDrivetrain>();
            fuelLitres = Mathf.Clamp(startingFuelLitres, 0f, tankCapacityLitres);
            UpdateEngineFuelState();
        }

        private void Update()
        {
            if (drivetrain == null || fuelLitres <= 0f) return;

            float load = Mathf.Clamp01(drivetrain.ThrottleDemand);
            float rpmLoad = Mathf.Clamp01((drivetrain.EngineRpm - 550f) / 1650f);
            float litresPerHour = Mathf.Lerp(idleConsumptionLitresPerHour,
                fullLoadConsumptionLitresPerHour, Mathf.Max(load, rpmLoad * 0.45f));
            float consumed = litresPerHour * Time.deltaTime / 3600f;
            if (consumed <= 0f) return;

            fuelLitres = Mathf.Max(0f, fuelLitres - consumed);
            UpdateEngineFuelState();
            FuelChanged?.Invoke(fuelLitres);
        }

        public void SetFuelStationAccess(bool isInside, int pricePerLitre)
        {
            insideFuelStation = isInside;
            fuelPricePerLitre = Mathf.Max(0, pricePerLitre);
        }

        public bool RefuelAtStation()
        {
            if (!insideFuelStation || fuelLitres >= tankCapacityLitres ||
                fuelPricePerLitre <= 0f)
                return false;

            int credits = Mathf.Max(0, PlayerPrefs.GetInt(BalanceKey, 0));
            int affordableLitres = credits / fuelPricePerLitre;
            float litresNeeded = tankCapacityLitres - fuelLitres;
            float litresToBuy = Mathf.Min(litresNeeded, affordableLitres);
            int cost = Mathf.CeilToInt(litresToBuy * fuelPricePerLitre);
            if (litresToBuy <= 0f || cost > credits) return false;

            fuelLitres = Mathf.Min(tankCapacityLitres, fuelLitres + litresToBuy);
            PlayerPrefs.SetInt(BalanceKey, credits - cost);
            PlayerPrefs.Save();
            UpdateEngineFuelState();
            FuelChanged?.Invoke(fuelLitres);
            return true;
        }

        private void UpdateEngineFuelState()
        {
            if (drivetrain != null) drivetrain.SetFuelAvailable(fuelLitres > 0.001f);
        }
    }
}
