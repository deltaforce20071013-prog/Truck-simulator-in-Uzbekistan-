#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UzbekistanTruckSimulator.Input;
using UzbekistanTruckSimulator.UI;
using UzbekistanTruckSimulator.Vehicle;
using UzbekistanTruckSimulator.Traffic;
using UzbekistanTruckSimulator.World;
using UzbekistanTruckSimulator.Mirrors;

namespace UzbekistanTruckSimulator.EditorTools
{
    public static class TruckPrototypeSceneBuilder
    {
        [MenuItem("Tools/Uzbekistan Truck Simulator/Create Driving Prototype Scene")]
        public static void CreateScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateRoad();
            CreateFuelStation();
            CreateTruck();
            CreateTrailer();
            CreateLighting();
            CreateCamera();
            CreateHud();
            CreateTrafficSpawner();

            const string folder = "Assets/Scenes";
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets", "Scenes");
            EditorSceneManager.SaveScene(scene, folder + "/TruckDrivingPrototype.unity");
            AssetDatabase.SaveAssets();
            Debug.Log("Driving prototype scene created at Assets/Scenes/TruckDrivingPrototype.unity. Configure Android build settings and test in Play Mode.");
        }

        private static void CreateRoad()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "TestGround";
            ground.transform.position = new Vector3(0f, -0.25f, 0f);
            ground.transform.localScale = new Vector3(120f, 0.5f, 120f);
            SetColor(ground, new Color(0.22f, 0.34f, 0.20f));

            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "AsphaltTestRoad";
            road.transform.position = new Vector3(0f, 0.02f, 0f);
            road.transform.localScale = new Vector3(12f, 0.12f, 110f);
            SetColor(road, new Color(0.12f, 0.13f, 0.14f));

            for (int i = -5; i <= 5; i++)
            {
                GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
                mark.name = "RoadCenterMark";
                mark.transform.position = new Vector3(0f, 0.09f, i * 10f);
                mark.transform.localScale = new Vector3(0.16f, 0.025f, 4f);
                Object.DestroyImmediate(mark.GetComponent<Collider>());
                SetColor(mark, new Color(0.92f, 0.88f, 0.62f));
            }
        }

        private static void CreateFuelStation()
        {
            GameObject station = new GameObject("PrototypeFuelStation");
            station.transform.position = new Vector3(14f, 1.5f, -15f);

            BoxCollider area = station.AddComponent<BoxCollider>();
            area.isTrigger = true;
            area.size = new Vector3(10f, 3f, 10f);
            station.AddComponent<FuelStationTrigger>();

            GameObject pump = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pump.name = "FuelPumpBlockout";
            pump.transform.SetParent(station.transform, false);
            pump.transform.localPosition = new Vector3(0f, -0.65f, 0f);
            pump.transform.localScale = new Vector3(1.2f, 1.7f, 1.2f);
            Object.DestroyImmediate(pump.GetComponent<Collider>());
            SetColor(pump, new Color(0.85f, 0.72f, 0.12f));
        }

        private static void CreateTruck()
        {
            GameObject truck = new GameObject("PrototypeTruck");
            truck.transform.position = new Vector3(0f, 0.85f, -15f);
            Rigidbody body = truck.AddComponent<Rigidbody>();
            body.mass = 12000f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chassis.name = "Chassis";
            chassis.transform.SetParent(truck.transform, false);
            chassis.transform.localPosition = new Vector3(0f, 0.15f, -0.15f);
            chassis.transform.localScale = new Vector3(2.45f, 0.85f, 5.7f);
            SetColor(chassis, new Color(0.72f, 0.73f, 0.75f));

            GameObject cab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cab.name = "CabBlockout";
            cab.transform.SetParent(truck.transform, false);
            cab.transform.localPosition = new Vector3(0f, 1.15f, 1.55f);
            cab.transform.localScale = new Vector3(2.35f, 1.85f, 2.1f);
            SetColor(cab, new Color(0.78f, 0.80f, 0.82f));

            WheelCollider[] colliders = new WheelCollider[4];
            Transform[] visuals = new Transform[4];
            Vector3[] positions =
            {
                new Vector3(-1.12f, -0.25f, 1.85f),
                new Vector3(1.12f, -0.25f, 1.85f),
                new Vector3(-1.12f, -0.25f, -1.85f),
                new Vector3(1.12f, -0.25f, -1.85f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject wheelObject = new GameObject("WheelCollider_" + i);
                wheelObject.transform.SetParent(truck.transform, false);
                wheelObject.transform.localPosition = positions[i];
                WheelCollider wheel = wheelObject.AddComponent<WheelCollider>();
                wheel.radius = 0.52f;
                wheel.suspensionDistance = 0.22f;
                wheel.mass = 150f;
                wheel.forceAppPointDistance = 0.15f;
                JointSpring spring = wheel.suspensionSpring;
                spring.spring = 350000f;
                spring.damper = 45000f;
                spring.targetPosition = 0.5f;
                wheel.suspensionSpring = spring;
                colliders[i] = wheel;

                GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.name = "WheelVisual_" + i;
                Object.DestroyImmediate(visual.GetComponent<Collider>());
                visual.transform.SetParent(truck.transform, true);
                visual.transform.localScale = new Vector3(1.02f, 0.22f, 1.02f);
                visual.transform.rotation = Quaternion.Euler(0f, 0f, 90f);
                SetColor(visual, new Color(0.055f, 0.055f, 0.06f));
                visuals[i] = visual.transform;
            }

            truck.AddComponent<TruckDrivetrain>();
            truck.AddComponent<TruckFuelSystem>();
            TruckVehicleController controller = truck.AddComponent<TruckVehicleController>();
            SetPrivate(controller, "frontLeft", colliders[0]);
            SetPrivate(controller, "frontRight", colliders[1]);
            SetPrivate(controller, "rearLeft", colliders[2]);
            SetPrivate(controller, "rearRight", colliders[3]);

            WheelVisualSynchronizer sync = truck.AddComponent<WheelVisualSynchronizer>();
            SetPrivate(sync, "wheelColliders", colliders);
            SetPrivate(sync, "wheelVisuals", visuals);

            MobileTruckInput input = truck.AddComponent<MobileTruckInput>();
            SetPrivate(input, "vehicle", controller);

            GameObject hitch = new GameObject("TractorHitchPoint");
            hitch.transform.SetParent(truck.transform, false);
            hitch.transform.localPosition = new Vector3(0f, 0.65f, -2.8f);

            TrailerCouplingController coupling = truck.AddComponent<TrailerCouplingController>();
            SetPrivate(coupling, "tractorBody", body);
            SetPrivate(coupling, "tractorController", controller);
            SetPrivate(coupling, "tractorHitchPoint", hitch.transform);
            truck.AddComponent<TruckMirrorAutoSetup>();
        }

        private static void CreateTrailer()
        {
            GameObject trailer = new GameObject("PrototypeTrailer");
            trailer.transform.position = new Vector3(0f, 0.85f, -23f);
            Rigidbody body = trailer.AddComponent<Rigidbody>();
            body.mass = 7500f;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            GameObject deck = GameObject.CreatePrimitive(PrimitiveType.Cube);
            deck.name = "TrailerDeckBlockout";
            deck.transform.SetParent(trailer.transform, false);
            deck.transform.localPosition = new Vector3(0f, 0.45f, -0.1f);
            deck.transform.localScale = new Vector3(2.5f, 1.1f, 9f);
            SetColor(deck, new Color(0.25f, 0.30f, 0.34f));

            GameObject hitch = new GameObject("TrailerKingpin");
            hitch.transform.SetParent(trailer.transform, false);
            hitch.transform.localPosition = new Vector3(0f, 0.65f, 3.4f);

            WheelCollider[] wheels = new WheelCollider[2];
            for (int i = 0; i < wheels.Length; i++)
            {
                GameObject axle = new GameObject("TrailerWheelCollider_" + i);
                axle.transform.SetParent(trailer.transform, false);
                axle.transform.localPosition = new Vector3(i == 0 ? -1.1f : 1.1f, -0.25f, -2.8f);
                WheelCollider wheel = axle.AddComponent<WheelCollider>();
                wheel.radius = 0.52f;
                wheel.suspensionDistance = 0.18f;
                wheels[i] = wheel;
            }

            TrailerPhysicsController physics = trailer.AddComponent<TrailerPhysicsController>();
            SetPrivate(physics, "trailerHitch", hitch.transform);
            SetPrivate(physics, "trailerWheels", wheels);
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Sun");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.60f);
        }

        private static void CreateCamera()
        {
            GameObject cameraObject = new GameObject("Main Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 65f;
            cameraObject.AddComponent<AudioListener>();
            TruckOrbitCameraController orbit = cameraObject.AddComponent<TruckOrbitCameraController>();
            GameObject truck = GameObject.Find("PrototypeTruck");
            SetPrivate(orbit, "target", truck.transform);
            cameraObject.transform.position = new Vector3(0f, 5f, -25f);
        }

        private static void CreateHud()
        {
            GameObject hudObject = new GameObject("MobileTruckHud");
            MobileTruckHud hud = hudObject.AddComponent<MobileTruckHud>();
            GameObject truck = GameObject.Find("PrototypeTruck");
            MobileTruckInput input = truck.GetComponent<MobileTruckInput>();
            TrailerCouplingController coupling = truck.GetComponent<TrailerCouplingController>();
            SetPrivate(hud, "input", input);
            SetPrivate(hud, "coupling", coupling);
            SetPrivate(hud, "fuelSystem", truck.GetComponent<TruckFuelSystem>());
            SetPrivate(hud, "cameraController", Camera.main.GetComponent<TruckOrbitCameraController>());
        }

        private static void CreateTrafficSpawner()
        {
            const string prefabFolder = "Assets/Prefabs";
            if (!AssetDatabase.IsValidFolder(prefabFolder))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            GameObject car = new GameObject("AI_Traffic_Car");
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "TrafficCarBody";
            body.transform.SetParent(car.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            body.transform.localScale = new Vector3(1.8f, 1.3f, 4f);
            SetColor(body, new Color(0.72f, 0.18f, 0.12f));
            GameObject cabin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cabin.name = "TrafficCarCabin";
            cabin.transform.SetParent(car.transform, false);
            cabin.transform.localPosition = new Vector3(0f, 1.45f, -0.25f);
            cabin.transform.localScale = new Vector3(1.55f, 0.85f, 1.8f);
            SetColor(cabin, new Color(0.22f, 0.30f, 0.36f));
            Rigidbody carBody = car.AddComponent<Rigidbody>();
            carBody.mass = 1400f;
            carBody.interpolation = RigidbodyInterpolation.Interpolate;
            car.AddComponent<TrafficVehicleAI>();
            string prefabPath = prefabFolder + "/AI_Traffic_Car.prefab";
            PrefabUtility.SaveAsPrefabAsset(car, prefabPath);
            Object.DestroyImmediate(car);

            GameObject manager = new GameObject("AI_Traffic_Manager");
            TrafficVehicleSpawner spawner = manager.AddComponent<TrafficVehicleSpawner>();
            var serialized = new SerializedObject(spawner);
            serialized.FindProperty("vehiclePrefab").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<TrafficVehicleAI>(prefabPath);
            serialized.FindProperty("maximumVehicles").intValue = 8;
            serialized.FindProperty("spawnIntervalSeconds").floatValue = 4f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void SetPrivate(Object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            if (field != null) field.SetValue(target, value);
        }

        private static void SetColor(GameObject target, Color color)
        {
            Renderer renderer = target.GetComponent<Renderer>();
            if (renderer == null) return;
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            renderer.sharedMaterial = material;
        }
    }
}
#endif