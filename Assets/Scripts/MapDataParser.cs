using System.IO;
using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;

public class MapDataParser : MonoBehaviour
{
    [SerializeField] private GameObject dot;
    [SerializeField] private GameObject street;
    [Header("GeoJSON file")]
    [SerializeField] private UnityEngine.TextAsset geoJsonFile;

    [SerializeField] private float shrincFactor = 10f;
    private GeoJsonFeatureCollection data;

    private double originLat;
    private double originLon;

    private Dictionary<int, Color> colorForID = new();
    private Dictionary<string, Color> colorForName = new();

    void Awake()
    {
        // string content = File.ReadAllText(Application.dataPath + "./Ressources/dataTest.geojson");
        // data = JsonUtility.FromJson<GeoJsonFeatureCollection>(content);
        data = JsonConvert.DeserializeObject<GeoJsonFeatureCollection>(geoJsonFile.text);
        Debug.Log($"Loaded {data.features.Length} features");
        var firstFeature = data.features[0];
        var firstPoint = firstFeature.geometry.coordinates[0][0];

        

        originLon = firstPoint[0];
        originLat = firstPoint[1];

        foreach (var feature in data.features)
        {
            
            foreach (var line in feature.geometry.coordinates)
            {
                int code = feature.properties.code;
                string name = feature.properties.name;
                //Color randomColor = getRandomColor();
                print(feature.properties.name);

                // if(!colorForID.ContainsKey(code)) 
                // {
                //     colorForID.Add(code, getRandomColor());
                // }

                if(!colorForName.ContainsKey(name)) 
                {
                    colorForName.Add(name, getRandomColor());
                }
                Color random = getRandomColor();
                var objStreet = Instantiate(street, new Vector3(0,0,0), Quaternion.identity);
                    
                objStreet.TryGetComponent<LineRenderer>(out LineRenderer lineRend);
                
                colorForID.TryGetValue(code, out Color IDColor);
                colorForName.TryGetValue(name, out Color NColor);
                var gradient = new Gradient();

                var colors = new GradientColorKey[1];
                colors[0] = new GradientColorKey(NColor, 0.0f);
                
                var alphas = new GradientAlphaKey[1];
                alphas[0] = new GradientAlphaKey(1f, 1f);

                gradient.SetKeys(colors, alphas);

                lineRend.colorGradient = gradient;
                int i = 0;
                List<Vector3> worldPositions = new();
                foreach (var point in line)
                {
                    Vector3 worldPos = LatLonToUnity(point[0], point[1], originLon, originLat);
                    worldPositions.Add(worldPos);
                    var objDot = Instantiate(dot, worldPos, Quaternion.identity);
                    //objDot.transform.parent = street.transform;
                    colorForID.TryGetValue(code, out Color IDColor2);
                    colorForName.TryGetValue(name, out Color nameColor);
                    objDot.GetComponent<SpriteRenderer>().color = nameColor;

                    i++;
                }
                assignPointsToLine(lineRend, worldPositions, i);
            }
        }
    }

    private Color getRandomColor()
    {
        float r = Random.Range(0f, 1f);
        float g = Random.Range(0, 1f);
        float b = Random.Range(0f, 1f);
        
        //print("New Color: " + r + g + b);
        Color randColor = new (r, g , b, 1);

        return randColor;
    }

    private void assignPointsToLine(LineRenderer lineRend, List<Vector3> worldPositions, int size)
    {
        lineRend.positionCount = size;

        for(int i = 0; i < worldPositions.Count; i++)
        {
            lineRend.SetPosition(i, worldPositions[i]);
        }
    }

    const double EarthRadius = 6378137.0; // meters (WGS84)

    Vector3 LatLonToUnity(double lon,double lat,double originLon, double originLat)
    {
        double latRad = lat * Mathf.Deg2Rad;
        double lonRad = lon * Mathf.Deg2Rad;
        double originLatRad = originLat * Mathf.Deg2Rad;
        double originLonRad = originLon * Mathf.Deg2Rad;

        double x = (lonRad - originLonRad) *
                EarthRadius *
                System.Math.Cos(originLatRad);

        double z = (latRad - originLatRad) *
                EarthRadius;

        return new Vector3((float)x / shrincFactor, (float)z / shrincFactor, 0f );
    }
}

[System.Serializable]
public class GeoJsonFeatureCollection
{
    public string type;
    public string name;
    public CRS crs;
    public Feature[] features;
}

[System.Serializable]
public class CRS
{
    public string type;
    public CRSProperties properties;
}

[System.Serializable]
public class CRSProperties
{
    public string name;
}

[System.Serializable]
public class Feature
{
    public string type;
    public FeatureProperties properties;
    public Geometry geometry;
}

[System.Serializable]
public class FeatureProperties
{
    public string osm_id;
    public int code;
    public string fclass;
    public string name;
    public string @ref;
    public string oneway;
    public int maxspeed;
    public int layer;
    public string bridge;
    public string tunnel;
}

[System.Serializable]
public class Geometry
{
    public string type;

    // [line][point][lon, lat]
    public double[][][] coordinates;
}

[System.Serializable]
public class Coordinate
{
    [JsonProperty(Order = 0)]
    public double lon;

    [JsonProperty(Order = 1)]
    public double lat;

    public Coordinate(double lon, double lat)
    {
        this.lon = lon;
        this.lat = lat;
    }
}
