using System;
using UnityEngine;
using UzbekistanTruckSimulator.Vehicle;

namespace UzbekistanTruckSimulator.Jobs
{
    [DisallowMultipleComponent]
    public sealed class CargoJobManager : MonoBehaviour
    {
        private const string BalanceKey = "UzbekistanTruckSimulator.Credits";

        [SerializeField] private TrailerCouplingController couplingController;
        [SerializeField] private TruckVehicleController truckController;

        private CargoJob activeJob;
        private TrailerPhysicsController loadedTrailer;
        private int balance;

        public CargoJob ActiveJob => activeJob;
        public int Balance => balance;
        public event Action<CargoJob> JobAccepted;
        public event Action<CargoJob, int> JobCompleted;

        private void Awake()
        {
            balance = Mathf.Max(0, PlayerPrefs.GetInt(BalanceKey, 0));
            if (couplingController == null)
                couplingController = GetComponent<TrailerCouplingController>();
            if (truckController == null)
                truckController = GetComponent<TruckVehicleController>();
        }

        public bool AcceptJob(CargoJob job)
        {
            if (job == null || activeJob != null || couplingController == null ||
                truckController == null)
                return false;

            TrailerPhysicsController trailer = couplingController.AttachedTrailer;
            if (trailer == null || !trailer.IsAttached)
                return false;

            trailer.SetPayloadMass(job.PayloadMassKg);
            loadedTrailer = trailer;
            activeJob = job;
            JobAccepted?.Invoke(activeJob);
            return true;
        }

        public bool TryCompleteDelivery(TruckVehicleController arrivingTruck)
        {
            if (activeJob == null || arrivingTruck == null ||
                arrivingTruck != truckController || couplingController == null)
                return false;

            TrailerPhysicsController currentTrailer = couplingController.AttachedTrailer;
            if (currentTrailer == null || currentTrailer != loadedTrailer ||
                !currentTrailer.IsAttached)
                return false;

            CargoJob completedJob = activeJob;
            int reward = completedJob.RewardCredits;
            currentTrailer.SetPayloadMass(0f);
            balance = Mathf.Max(0, balance + reward);
            PlayerPrefs.SetInt(BalanceKey, balance);
            PlayerPrefs.Save();

            activeJob = null;
            loadedTrailer = null;
            JobCompleted?.Invoke(completedJob, reward);
            return true;
        }

        public bool CancelJob()
        {
            if (activeJob == null) return false;

            if (loadedTrailer != null && loadedTrailer.IsAttached)
                loadedTrailer.SetPayloadMass(0f);

            activeJob = null;
            loadedTrailer = null;
            return true;
        }
    }
}
