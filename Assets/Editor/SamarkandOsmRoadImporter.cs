#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;
using UzbekistanTruckSimulator.Traffic;

namespace UzbekistanTruckSimulator.EditorTools
{
    public sealed class SamarkandOsmRoadImporter : EditorWindow
    {
        private const double South = 39.63700;
        private const double West = 66.94500;
        private const double North = 39.67300;
        private const double East = 67.00500;
        private const double OriginLat = 39.65500;
        private const double OriginLon = 66.97570;

        private const string OverpassUrl = "https://overpass-api.de/api/interpreter";
        private UnityWebRequest request;
        private UnityWebRequestAsyncOperation operation;
        private bool importing;
        private string status = "Ready. Imports mapped public roads in the Samarkand test-area bbox.";

        [MenuItem("Tools/Uzbekistan Truck Simulator/Import Samarkand Roads")]
        private static void Open()
        {
            GetWindow<SamarkandOsmRoadImporter>("Samarkand OSM Import");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Samarkand 1:1 Road Import", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Downloads OpenStreetMap road centerlines for the 4 x 4 km prototype area and creates scaled Unity road meshes. Internet access is required.",
                MessageType.Info);
            EditorGUILayout.LabelField("Bounds", South + ", " + West + " to " + North + ", " + East);
            EditorGUILayout.LabelField("Unity origin", OriginLat + " N, " + OriginLon + " E");
            EditorGUILayout.Space();

            using (new EditorGUI.DisabledScope(importing))
            {
                if (GUILayout.Button("Download and Build Road Meshes", GUILayout.Height(34)))
                    StartImport();
            }

            EditorGUILayout.HelpBox(status, importing ? MessageType.Info : MessageType.None);
        }

        private void StartImport()
        {
            string query =
                "[out:xml][timeout:90];" +
                "way[highway](" +
                South.ToString(CultureInfo.InvariantCulture) + "," +
                West.ToString(CultureInfo.InvariantCulture) + "," +
                North.ToString(CultureInfo.InvariantCulture) + "," +
                East.ToString(CultureInfo.InvariantCulture) +
                ");out geom;";

            request = new UnityWebRequest(OverpassUrl, "POST");
            byte[] body = System.Text.Encoding.UTF8.GetBytes("data=" + UnityWebRequest.EscapeURL(query));
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/x-www-form-urlencoded");
            request.timeout = 120;

            operation = request.SendWebRequest();
            importing = true;
            status = "Requesting OpenStreetMap road data...";
            EditorApplication.update += Poll;
        }

        private void Poll()
        {
            if (operation == null || !operation.isDone) return;
            EditorApplication.update -= Poll;
            importing = false;

            if (request.result != UnityWebRequest.Result.Success)
            {
                status = "Download failed: " + request.error + ". Try again later; public map servers may rate-limit requests.";
                request.Dispose();
                request = null;
                operation = null;
                Repaint();
                return;
            }

            try
            {
                int count = BuildRoads(request.downloadHandler.text);
                status = "Created " + count + " road objects. Save the open Unity scene to keep the imported roads.";
            }
            catch (Exception ex)
            {
                status = "Import error: " + ex.Message;
                Debug.LogException(ex);
            }
            finally
            {
                request.Dispose();
                request = null;
                operation = null;
                Repaint();
            }
        }

        private static int BuildRoads(string xml)
        {
            XDocument document = XDocument.Parse(xml);
            GameObject old = GameObject.Find("Samarkand_OSM_Roads");
            if (old != null) Undo.DestroyObjectImmediate(old);

            GameObject root = new GameObject("Samarkand_OSM_Roads");
            Undo.RegisterCreatedObjectUndo(root, "Import Samarkand OSM roads");

            Material roadMaterial = new Material(Shader.Find("Standard"));
            roadMaterial.name = "OSM_Road_Surface";
            roadMaterial.color = new Color(0.16f, 0.17f, 0.18f);

            int count = 0;
            var trafficRoutes = new List<OsmTrafficRoute>();
            foreach (XElement way in document.Root.Elements("way"))
            {
                XElement highwayTag = way.Elements("tag").FirstOrDefault(t => (string)t.Attribute("k") == "highway");
                if (highwayTag == null) continue;

                XElement geometry = way.Element("geometry");
                if (geometry == null) continue;

                var points = new List<Vector3>();
                foreach (XElement point in geometry.Elements("point"))
                {
                    double lat = Parse(point.Attribute("lat"));
                    double lon = Parse(point.Attribute("lon"));
                    points.Add(ToUnityPosition(lat, lon));
                }

                if (points.Count < 2) continue;

                string highway = (string)highwayTag.Attribute("v") ?? "residential";
                string name = way.Elements("tag")
                    .Where(t => (string)t.Attribute("k") == "name")
                    .Select(t => (string)t.Attribute("v"))
                    .FirstOrDefault();

                string osmWayId = (string)way.Attribute("id") ?? count.ToString(CultureInfo.InvariantCulture);
                string oneWay = way.Elements("tag")
                    .Where(t => (string)t.Attribute("k") == "oneway")
                    .Select(t => (string)t.Attribute("v"))
                    .FirstOrDefault() ?? "no";

                if (IsDrivableRoad(highway))
                {
                    if (oneWay == "-1")
                    {
                        var reverseOneWayPoints = new List<Vector3>(points);
                        reverseOneWayPoints.Reverse();
                        trafficRoutes.Add(CreateTrafficRoute(root.transform, reverseOneWayPoints, name, false, osmWayId));
                    }
                    else
                    {
                        trafficRoutes.Add(CreateTrafficRoute(root.transform, points, name, false, osmWayId));
                        if (oneWay != "yes" && oneWay != "1" && oneWay != "true")
                        {
                            var reversePoints = new List<Vector3>(points);
                            reversePoints.Reverse();
                            trafficRoutes.Add(CreateTrafficRoute(root.transform, reversePoints, name + "_Reverse", false, osmWayId));
                        }
                    }
                }

                float width = GetRoadWidth(highway);
                Mesh mesh = CreateRoadMesh(points, width);
                if (mesh == null) continue;

                GameObject road = new GameObject("OSM_" + highway + "_" + count + (string.IsNullOrEmpty(name) ? "" : "_" + name));
                road.transform.SetParent(root.transform, false);
                MeshFilter filter = road.AddComponent<MeshFilter>();
                filter.sharedMesh = mesh;
                MeshRenderer renderer = road.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = roadMaterial;
                MeshCollider collider = road.AddComponent<MeshCollider>();
                collider.sharedMesh = mesh;
                road.isStatic = true;
                count++;
            }

            ConnectTrafficRoutes(trafficRoutes, 3f);
            Selection.activeGameObject = root;
            return count;
        }

        private static bool IsDrivableRoad(string highway)
        {
            switch (highway)
            {
                case "motorway": case "motorway_link": case "trunk": case "trunk_link":
                case "primary": case "primary_link": case "secondary": case "secondary_link":
                case "tertiary": case "tertiary_link": case "unclassified": case "residential":
                case "living_street": case "service": case "road": case "track":
                    return true;
                default: return false;
            }
        }

        private static OsmTrafficRoute CreateTrafficRoute(Transform parent, List<Vector3> points, string name, bool loop, string roadSegmentId)
        {
            if (points == null || points.Count < 2) return null;
            GameObject routeObject = new GameObject("TrafficRoute_" + name);
            routeObject.transform.SetParent(parent, false);
            var routePoints = new Transform[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                GameObject waypoint = new GameObject("Waypoint_" + i);
                waypoint.transform.SetParent(routeObject.transform, false);
                waypoint.transform.position = points[i] + Vector3.up * 0.15f;
                routePoints[i] = waypoint.transform;
            }
            OsmTrafficRoute route = routeObject.AddComponent<OsmTrafficRoute>();
            route.Configure(routePoints, loop, roadSegmentId);
            return route;
        }

        private static void ConnectTrafficRoutes(List<OsmTrafficRoute> routes, float connectionDistance)
        {
            float maxDistanceSquared = connectionDistance * connectionDistance;
            for (int i = 0; i < routes.Count; i++)
            {
                OsmTrafficRoute source = routes[i];
                if (source == null || source.Waypoints == null || source.Waypoints.Length < 2)
                    continue;

                Vector3 endpoint = source.Waypoints[source.Waypoints.Length - 1].position;
                var connected = new List<OsmTrafficRoute>();
                for (int j = 0; j < routes.Count; j++)
                {
                    if (i == j) continue;
                    OsmTrafficRoute candidate = routes[j];
                    if (candidate == null || candidate.Waypoints == null || candidate.Waypoints.Length < 2)
                        continue;

                    if (source.RoadSegmentId == candidate.RoadSegmentId)
                        continue;

                    Vector3 startpoint = candidate.Waypoints[0].position;
                    if ((endpoint - startpoint).sqrMagnitude <= maxDistanceSquared)
                        connected.Add(candidate);
                }

                source.SetNextRoutes(connected.ToArray());
            }
        }

        private static double Parse(XAttribute attribute)
        {
            return double.Parse(attribute.Value, CultureInfo.InvariantCulture);
        }

        private static Vector3 ToUnityPosition(double lat, double lon)
        {
            const double earthRadius = 6378137.0;
            double lat0 = OriginLat * Math.PI / 180.0;
            double x = (lon - OriginLon) * Math.PI / 180.0 * earthRadius * Math.Cos(lat0);
            double z = (lat - OriginLat) * Math.PI / 180.0 * earthRadius;
            return new Vector3((float)x, 0.04f, (float)z);
        }

        private static float GetRoadWidth(string highway)
        {
            switch (highway)
            {
                case "motorway": return 14f;
                case "trunk": return 12f;
                case "primary": return 10f;
                case "secondary": return 8f;
                case "tertiary": return 7f;
                case "residential": return 6f;
                case "unclassified": return 5.5f;
                case "service": return 4f;
                case "track": return 3.5f;
                default: return 5f;
            }
        }

        private static Mesh CreateRoadMesh(List<Vector3> points, float width)
        {
            int n = points.Count;
            Vector3[] vertices = new Vector3[n * 2];
            Vector2[] uv = new Vector2[n * 2];
            int[] triangles = new int[(n - 1) * 6];

            float distance = 0f;
            for (int i = 0; i < n; i++)
            {
                Vector3 direction;
                if (i == 0) direction = (points[1] - points[0]).normalized;
                else if (i == n - 1) direction = (points[n - 1] - points[n - 2]).normalized;
                else direction = (points[i + 1] - points[i - 1]).normalized;

                Vector3 side = Vector3.Cross(Vector3.up, direction).normalized;
                if (side.sqrMagnitude < 0.001f) side = Vector3.right;

                vertices[i * 2] = points[i] - side * (width * 0.5f);
                vertices[i * 2 + 1] = points[i] + side * (width * 0.5f);
                if (i > 0) distance += Vector3.Distance(points[i - 1], points[i]);
                uv[i * 2] = new Vector2(0f, distance / 5f);
                uv[i * 2 + 1] = new Vector2(1f, distance / 5f);
            }

            int t = 0;
            for (int i = 0; i < n - 1; i++)
            {
                int a = i * 2;
                int b = a + 1;
                int c = a + 2;
                int d = a + 3;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }

            Mesh mesh = new Mesh();
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.name = "OSM_Road_Mesh";
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = triangles;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
#endif
