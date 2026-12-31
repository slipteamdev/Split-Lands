using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Map : MonoBehaviour
{
    public enum Team { Team1, Team2, None }

    private static Map Instance;

    [SerializeField] private Image mask;
    [SerializeField] private Sprite startMask;
    [SerializeField] private Sprite startMaskEdge;
    [Space]
    [SerializeField] private MeshFilter edgesMeshFilter;
    [SerializeField] private MeshCollider edgesMeshCollider;
    [Space]

    private Transform player1;
    private Transform player2;

    private Texture2D terrainMask;
    private byte[,] terrainData;

    public static int[] pixelCount;
    public static float normalicedProgress => (float)pixelCount[0] / (pixelCount[0] + pixelCount[1]); // Devuelve el porcentaje de terreno controlado por el equipo 1, normalizado

    public int MapWidth => terrainMask.width;
    public int MapHeight => terrainMask.height;

    private const float TEAM1_MASK_VALUE = 0f;
    private const float TEAM2_MASK_VALUE = 1f;

    private static bool team1Protected = false;
    private static bool team2Protected = false;

    public static void ToggleProtection(Team team, bool protection)
    {
        if (team == Team.Team1) team1Protected = protection;
        if (team == Team.Team2) team2Protected = protection;
    }

    public void SetPlayer(Transform transform, int playerIndex)
    {
        if (playerIndex == 0) player1 = transform; else player2 = transform;
    }

    private List<Vector3> edgesVertices = new List<Vector3>(32000);
    private List<int> edgesTriangles = new List<int>(32000);
    private Mesh edgesMesh;
    private void Awake()
    {
        Instance = this;
        pixelCount = new int[2] { 0, 0 };

        InitMask();
    }

    private void InitMask()
    {
        terrainMask = Instantiate(startMask.texture);
        terrainData = new byte[terrainMask.width, terrainMask.height];
        edgesMesh = new Mesh
        {
            indexFormat = UnityEngine.Rendering.IndexFormat.UInt32
        };

        mask.sprite = Sprite.Create(terrainMask, startMask.rect, new Vector2(0.5f, 0.5f), 100);

        Color[] edge_pixels = startMaskEdge.texture.GetPixels();
        Color[] mask_pixels = terrainMask.GetPixels();
        int width = terrainMask.width;

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < terrainMask.height; j++)
            {
                int index = i + j * width;
                Color color = edge_pixels[index];

                if (color.r < 0.5f && color.b > 0.5f)
                {
                    mask_pixels[index] = new Color(1f, 1f, 1f, TEAM1_MASK_VALUE);
                    terrainData[i, j] = 1;
                    pixelCount[0]++;
                }
                else if (color.r > 0.5f && color.b < 0.5f)
                {
                    mask_pixels[index] = new Color(1f, 1f, 1f, TEAM2_MASK_VALUE);
                    terrainData[i, j] = 2;
                    pixelCount[1]++;
                }
                else
                {
                    mask_pixels[index] = new Color(1f, 1f, 1f, TEAM2_MASK_VALUE);
                    terrainData[i, j] = 0;
                }
            }
        }

        terrainMask.SetPixels(mask_pixels);
        terrainMask.Apply();

        UpdateEdgesMesh();
    }

    public static void Draw(Vector2 position, Sprite destruction, Team team) => Draw(((int)position.x), ((int)position.y), destruction, team, Vector2.right);
    public static void Draw(Vector2 position, Sprite destruction, Team team, Vector2 direction) => Draw(((int)position.x), ((int)position.y), destruction, team, direction);
    public static void Draw(int x, int y, Sprite destruction, Team team) => Draw(x, y, destruction, team, Vector2.right);

    private static void transform_position(ref int x, ref int y)
    {
        /*
        float viewport_x = ((float)x / Screen.width) + 0.5f;
        float viewport_y = ((float)y / Screen.height) + 0.5f;
        */
        /**/
        float viewport_x = ((float)x / 1920) + 0.5f;
        float viewport_y = ((float)y / 1080) + 0.5f;


        x = Mathf.FloorToInt(viewport_x * Instance.MapWidth);
        y = Mathf.FloorToInt(viewport_y * Instance.MapHeight);
    }

    private const int ENEMY_UNDRAWABLE_DISTANCE = 24;
    public static void Draw(int x, int y, Sprite destruction, Team team, Vector2 direction)
    {
        if (team == Team.Team1 && team2Protected) return;
        if (team == Team.Team2 && team1Protected) return;

        int width = destruction.texture.width;
        int height = destruction.texture.height;
        float half_width = width * 0.5f;
        float half_height = height * 0.5f;

        int enemyX = 0;
        int enemyY = 0;
        if (team == Team.Team1)
        {
            enemyX = ((int)Instance.player2.transform.localPosition.x);
            enemyY = ((int)Instance.player2.transform.localPosition.y);
        }
        else
        {
            enemyX = ((int)Instance.player1.transform.localPosition.x);
            enemyY = ((int)Instance.player1.transform.localPosition.y);
        }

        transform_position(ref x, ref y);
        transform_position(ref enemyX, ref enemyY);

        direction = direction.normalized;

        float rotation_half_x = Mathf.Abs(half_width * direction.x) + Mathf.Abs(half_height * direction.y);
        float rotation_half_y = Mathf.Abs(half_width * direction.y) + Mathf.Abs(half_height * direction.x);

        int rotation_box_min_x = Mathf.FloorToInt(-rotation_half_x);
        int rotation_box_max_x = Mathf.CeilToInt(rotation_half_x);
        int rotation_box_min_y = Mathf.FloorToInt(-rotation_half_y);
        int rotation_box_max_y = Mathf.CeilToInt(rotation_half_y);

        Color[] brush_pixels = destruction.texture.GetPixels();
        bool has_updated = false;
        byte team_index = (byte)(team + 1);

        for (int i = rotation_box_min_x; i <= rotation_box_max_x; i++)
        {
            int x_pos = x + i;
            if (x_pos < 0 || x_pos >= Instance.MapWidth) continue;

            for (int j = rotation_box_min_y; j <= rotation_box_max_y; j++)
            {
                int y_pos = y + j;
                if (y_pos < 0 || y_pos >= Instance.MapHeight) continue;

                float x_local = i * direction.x + j * direction.y;
                float y_local = -i * direction.y + j * direction.x;

                int src_x = Mathf.FloorToInt(x_local + half_width);
                int src_y = Mathf.FloorToInt(y_local + half_height);

                if (src_x < 0 || src_x >= width || src_y < 0 || src_y >= height) continue;

                float dist = Vector2.Distance(new Vector2(x_pos, y_pos), new Vector2(enemyX, enemyY));
                if (dist < ENEMY_UNDRAWABLE_DISTANCE) continue;

                Color color = brush_pixels[src_x + src_y * width];
                if (color.a < 0.5f) continue;

                if (Instance.terrainData[x_pos, y_pos] != team_index)
                {
                    has_updated = true;

                    if (color == Color.white)
                    {
                        if (Instance.terrainData[x_pos, y_pos] != 0)
                            pixelCount[Instance.terrainData[x_pos, y_pos] - 1] -= 1;

                        Instance.terrainData[x_pos, y_pos] = 0;
                        Instance.terrainMask.SetPixel(x_pos, y_pos, new Color(1, 1, 1, TEAM2_MASK_VALUE));
                    }
                    else
                    {
                        if (Instance.terrainData[x_pos, y_pos] != 0)
                            pixelCount[Instance.terrainData[x_pos, y_pos] - 1] -= 1;

                        pixelCount[team_index - 1]++;
                        Instance.terrainData[x_pos, y_pos] = team_index;
                        Instance.terrainMask.SetPixel(x_pos, y_pos, new Color(1, 1, 1, team == Team.Team1 ? TEAM1_MASK_VALUE : TEAM2_MASK_VALUE));
                    }
                }
            }
        }

        if (!has_updated) return;

        FixNonsenseEdges(x - (width / 2), y - (height / 2), destruction, team);

        Instance.terrainMask.Apply();
        Instance.UpdateEdgesMesh();
    }

    private static void FixNonsenseEdges(int x, int y, Sprite destruction, Team team)
    {
        int width = destruction.texture.width;
        int height = destruction.texture.height;

        for (int a = 0; a < width; a++)
        {
            for (int b = 0; b < height; b++)
            {
                int x_pos = x + a;
                int y_pos = y + b;

                if (x_pos < 0 || x_pos >= Instance.MapWidth || y_pos < 0 || y_pos >= Instance.MapHeight)
                    continue;

                byte current_team = Instance.terrainData[x_pos, y_pos];
                if (current_team == 0) continue;

                bool has_same_team_neighbor = false;
                bool has_enemy_team_neighbor = false;

                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        if (i == 0 && j == 0) continue;

                        int neighbor_x = x_pos + i;
                        int neighbor_y = y_pos + j;

                        if (neighbor_x >= 0 && neighbor_x < Instance.MapWidth && neighbor_y >= 0 && neighbor_y < Instance.MapHeight)
                        {
                            byte neighbor_team = Instance.terrainData[neighbor_x, neighbor_y];

                            if (neighbor_team == current_team) has_same_team_neighbor = true;
                            else if (neighbor_team != 0) has_enemy_team_neighbor = true;
                        }
                    }
                }

                if (!has_same_team_neighbor)
                {
                    Debug.Log($"Fixing nonsense edge at ({x_pos}, {y_pos}) for team {current_team}");
                    pixelCount[current_team - 1]--;

                    if (has_enemy_team_neighbor)
                    {
                        byte other_team = current_team == 1 ? (byte)2 : (byte)1;
                        Instance.terrainData[x_pos, y_pos] = other_team;
                        pixelCount[other_team - 1]++;

                        float mask_value = other_team == 1 ? TEAM1_MASK_VALUE : TEAM2_MASK_VALUE;
                        Instance.terrainMask.SetPixel(x_pos, y_pos, new Color(1f, 1f, 1f, mask_value));
                    }
                    else
                    {
                        Instance.terrainData[x_pos, y_pos] = 0;
                        Instance.terrainMask.SetPixel(x_pos, y_pos, new Color(1f, 1f, 1f, TEAM2_MASK_VALUE));
                    }
                }
            }
        }
    }

    /*
    private static readonly Vector3[][] VertsTable = new Vector3[][]
    {
        null, // 0
        new[] { new Vector3(0, 1f), new Vector3(0, 0.5f), new Vector3(0.5f, 1) }, // 1
        new[] { new Vector3(1, 1), new Vector3(1, 0.5f), new Vector3(0.5f, 1) }, // 2
        new[] { new Vector3(0, 0.5f), new Vector3(0, 1), new Vector3(1, 1), new Vector3(1, 0.5f) }, // 3
        new[] { new Vector3(1, 0), new Vector3(0.5f, 0), new Vector3(1, 0.5f) }, // 4
        new[] { new Vector3(0, 0.5f), new Vector3(0, 1), new Vector3(0.5f, 1), new Vector3(1, 0), new Vector3(0.5f, 0), new Vector3(1, 0.5f) }, // 5
        new[] { new Vector3(0.5f, 0), new Vector3(0.5f, 1), new Vector3(1, 1), new Vector3(1, 0) }, // 6
        new[] { new Vector3(0, 1), new Vector3(1, 1), new Vector3(1, 0), new Vector3(0.5f, 0), new Vector3(0, 0.5f) }, // 7
        new[] { new Vector3(0, 0.5f), new Vector3(0, 0), new Vector3(0.5f, 0) }, // 8
        new[] { new Vector3(0, 0), new Vector3(0.5f, 0), new Vector3(0.5f, 1), new Vector3(0, 1) }, // 9
        new[] { new Vector3(0, 0), new Vector3(0, 0.5f), new Vector3(0.5f, 0), new Vector3(1, 1), new Vector3(0.5f, 1), new Vector3(1, 0.5f) }, // 10
        new[] { new Vector3(0, 0), new Vector3(0, 1), new Vector3(1, 1), new Vector3(1, 0.5f), new Vector3(0.5f, 0) }, // 11
        new[] { new Vector3(0, 0), new Vector3(1, 0), new Vector3(1, 0.5f), new Vector3(0, 0.5f) }, // 12
        new[] { new Vector3(0, 0), new Vector3(0, 1), new Vector3(0.5f, 1), new Vector3(1, 0.5f), new Vector3(1, 0) }, // 13
        new[] { new Vector3(1, 1), new Vector3(1, 0), new Vector3(0, 0), new Vector3(0, 0.5f), new Vector3(0.5f, 1) } // 14
    };
    private static readonly int[][] TriangsTable = new int[][]
    {
        null, // 0
        new[] { 2, 1, 0 }, // 1
        new[] { 0, 1, 2 }, // 2
        new[] { 0, 1, 2, 0, 2, 3 }, // 3
        new[] { 0, 1, 2 }, // 4
        new[] { 0, 1, 2, 3, 4, 5, 4, 0, 5, 0, 2, 5 }, // 5
        new[] { 0, 1, 2, 0, 2, 3 }, // 6
        new[] { 2, 3, 1, 3, 4, 1, 4, 0, 1 }, // 7
        new[] { 2, 1, 0 }, // 8
        new[] { 1, 0, 2, 0, 3, 2 }, // 9
        new[] { 0, 1, 2, 5, 4, 3, 1, 4, 2, 4, 5, 1 }, // 10
        new[] { 0, 1, 2, 0, 2, 3, 4, 0, 3 }, // 11
        new[] { 0, 3, 2, 0, 2, 1 }, // 12
        new[] { 0, 1, 2, 0, 2, 3, 0, 3, 4 }, // 13
        new[] { 0, 1, 4, 1, 3, 4, 1, 2, 3 } // 14
    };
    */
    private readonly Vector3[] PIXEL_VERTS = new Vector3[4]
    {
        new Vector3(0, 0),
        new Vector3(1, 0),
        new Vector3(0, 1),
        new Vector3(1, 1)
    };
    private readonly int[] PIXEL_TRIANGS = new int[6] { 2, 1, 0, 2, 3, 1 };
    private void UpdateEdgesMesh()
    {
        edgesVertices.Clear();
        edgesTriangles.Clear();

        int width = terrainMask.width;
        int height = terrainMask.height;

        for (int i = 1; i < width - 1; i++)
        {
            for (int j = 1; j < height - 1; j++)
            {
                int a = terrainData[i, j] == 1 ? 1 : 0;
                int b = terrainData[i + 1, j] == 1 ? 1 : 0;
                int c = terrainData[i + 1, j + 1] == 1 ? 1 : 0;
                int d = terrainData[i, j + 1] == 1 ? 1 : 0;

                int result = a + b + c + d;

                if (result == 0 || result == 4) continue;

                int vertices_count = edgesVertices.Count;
                Vector3 offset = new Vector3(i + 0.5f, j + 0.5f, 0f);

                for (int k = 0; k < PIXEL_VERTS.Length; k++)
                {
                    edgesVertices.Add(PIXEL_VERTS[k] + offset);
                }

                for (int k = 0; k < PIXEL_TRIANGS.Length; k++)
                {
                    edgesTriangles.Add(vertices_count + PIXEL_TRIANGS[k]);
                }
            }
        }

        edgesMesh.Clear();
        edgesMesh.SetVertices(edgesVertices);
        edgesMesh.SetTriangles(edgesTriangles, 0);

        edgesMesh.RecalculateNormals();
        edgesMesh.RecalculateTangents();

        edgesMeshFilter.mesh = edgesMesh;
        edgesMeshCollider.sharedMesh = edgesMesh;
    }

    public static Team ReadPixelAt(float x, float y) => ReadPixelAt(((int)x), ((int)y));
    public static Team ReadPixelAt(int x, int y)
    {
        transform_position(ref x, ref y);

        if (x < 0 || y < 0 || x >= Instance.MapWidth || y >= Instance.MapHeight) return Team.None;

        return Instance.terrainData[x, y] == 1 ? Team.Team1 : Instance.terrainData[x, y] == 2 ? Team.Team2 : Team.None;
    }

    public static Vector2 FindNearestEnemyPixel(float x_local, float y_local, Team team) => FindNearestEnemyPixel(((int)x_local), ((int)y_local), team);
    public static Vector2 FindNearestEnemyPixel(int x_local, int y_local, Team team)
    {
        transform_position(ref x_local, ref y_local);
        /*
        float viewport_x = ((float)x_local / Screen.width) + 0.5f;
        float viewport_y = ((float)y_local / Screen.height) + 0.5f;

        x_local = Mathf.FloorToInt(viewport_x * Instance.MapWidth);
        y_local = Mathf.FloorToInt(viewport_y * Instance.MapHeight);
        */

        int equipo = team == Team.Team1 ? 1 : 2;

        int radioMaximo = 540;

        Vector2 mejorCasilla = Vector2.zero;
        float distanciaMinima = float.MaxValue;

        for (int radio = 1; radio <= radioMaximo; radio++)
        {
            for (int i = radio; i >= -radio; i--)
            {
                for (int j = -radio; j <= radio; j++)
                {
                    if (Mathf.Abs(i) != radio && Mathf.Abs(j) != radio)
                        continue;

                    // ESTO DE VEZ EN CUANDO ME LO CAMBIA GITHUB, ECHADLE UN OJO PA QUE ESTE BIEN
                    int nx = x_local + i;
                    int ny = y_local + j;

                    if (nx < 0 || ny < 0 || nx >= (Instance.MapWidth) || ny >= (Instance.MapHeight)) continue;

                    if (Instance.terrainData[nx, ny] != equipo)
                    {
                        //return new Vector2(i, j);
                        float distancia = i * i + j * j;

                        if (distancia < distanciaMinima)
                        {
                            distanciaMinima = distancia;
                            mejorCasilla = new Vector2(i, j);
                        }
                    }
                }
            }

            if (radioMaximo == 540 && mejorCasilla != Vector2.zero)
            {
                radioMaximo = radio + 2;
            }
        }

        if (mejorCasilla != Vector2.zero)
        {
            return mejorCasilla;
        }

        return Vector2.zero; // no me deja devolver null, puta mierda
    }
}