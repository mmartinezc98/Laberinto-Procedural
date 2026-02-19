using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Maze : MonoBehaviour
{
    /* para añadirlo al multujugador el fncionamiento es el siguiente: creamos el mapa, pero como es muy costoso de pasar por red
     por la texturas y tal, en vez de pasar el mapa en si vamos a generar una semilla y la semilla es la que compartimos con los players*/

    #region VARIABLES DE LA CONFIGURACION DEL LABERINTO

    [Header ("Variables de la configuracion del laberinto")]
    [SerializeField] private int _width = 10;
    [SerializeField] private int _heigth = 10;
    [SerializeField] private float _cellSize= 1f; //tamaño de la celda, debe coincidir con la escala
    #endregion

    #region VARIABLES DE LOS PREFABS
    [Header("Variables los prefabs")]
    [SerializeField] private GameObject _cellPrefab; //las cuatro paredes creadas al principio
    [SerializeField] private GameObject _keyPrefab;
    [SerializeField] private GameObject _exitPrefab;
    [SerializeField] private GameObject _playerPrefab;


    #endregion

    #region VARIABLES DEL JUGADOR


    #endregion

    private MazeCell[,] grid; //matriz de la clase para los datos y las paredes de cada cell individual


    // Start is called before the first frame update
    void Start()
    {
        //1. Inicializamos 
        InitialGrid();
        //2. Ejecutamos el algoritmo
        GenerateMaze(0,0);
        //3. Colocamos los distintos elementos (llaves, puertas y player
        PlaceItems();
        //4. Ponemos la cámara en su posicion
        PlaceCamera();
        
    }


    /// <summary>
    /// Metodo para colocar las llaves y la salida
    /// </summary>
    private void PlaceItems()
    {
        //intanciamos la salida (arriba a la derecha)
        Vector3 exitPosition = new Vector3((_width-1)* _cellSize,0.1f, (_heigth - 1) * _cellSize); //nos situamos en mitad de la celda

        //instanciamos al jugador
        Vector3 playerPos = new Vector3(0, 0.5f, 0);
        Instantiate(_playerPrefab, playerPos, Quaternion.identity);


        GameObject exit = Instantiate(_exitPrefab, exitPosition, Quaternion.identity); //instanciamos el prefab de la llave
        //exit.tag = "Salida";

        //intanciamos las llaves
        int posXKey; //=Random.Range(0, _width);  
        int posYKey; //=Random.Range(0, _heigth);   

        //comprobamos que mientras la posicion x sea

        do
        {
            posXKey = Random.Range(0, _width);
            posYKey = Random.Range(0, _heigth);
        } while (posXKey == 0 && posYKey == 0);


        Vector3 keyPosition = new Vector3(posXKey * _cellSize, 0.1f, posYKey * _cellSize); //nos situamos en mitad de la celda
        Instantiate(_keyPrefab, keyPosition, Quaternion.identity);  

    }

    /// <summary>
    /// metodo para que la camara se ajuste al laberinto dependiendo de la anchura y altura
    /// </summary>
    /// <exception cref="NotImplementedException"></exception>

    #region POSICIONAMIENTO DE LA CAMARA DEPENDIENDO DEL TAMAÑO DEL LABERINTO
    private void PlaceCamera()
    {
        Camera cam = Camera.main;

        //primero calculamos la posicion
        float centroX = (_width * _cellSize) / 2f - (_cellSize/2f);
        float centroZ = (_heigth * _cellSize) / 2f - (_cellSize/2f);

        //calculamos la altura
        float altura = Mathf.Max(_width, _heigth) * _cellSize * 1.1f;

        //seteamos la nueva posicion a la camara
        cam.transform.position = new Vector3(centroX, altura , centroZ);

        //importante darle la vuelta a la camara
        cam.transform.rotation= Quaternion.Euler(90,0,0);
    }
    #endregion


    #region METODO DE GERNERACION DEL LABERINTO ALEATORIO
    /// <summary>
    /// generacion aleatoria con bACKTRACKING (cuando no tiene salida vuelve para atras)
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>

    private void GenerateMaze(int x, int y) //crea el camino de inicio hasta el final y luego, al volver hacia atras se crean los subcaminos
    {
        grid[x, y].isVisited = true;

        //Creamos una lista en la que ponemos las paredes que debemos romper para su salida (direcciones) hay q romper la mia y la opuesta
        List<(int dx, int dy, string wallA, string wallB)> directions = new List<(int dx, int dy, string, string)> //lista de las distintas opciones
     {
         (0,1,"Wall_N","Wall_S"),  //Direccion norte
         (0,-1,"Wall_S","Wall_N"), //direccion sur
         (1,0,"Wall_E","Wall_W"), //direccion este
         (-1,0,"Wall_W","Wall_E") //direccion oeste
     };

        //Direcciones aleatorias. 
        for (int i = 0; i < directions.Count; i++)
        {
            var temp = directions[i]; //cogemos una direccion
            int r = UnityEngine.Random.Range(i, directions.Count); //barajamos la lista de las direcciones una (norte, sur, este, oeste) para no recorrerla en el misno sentido (norte->sur->este->oeste)
            directions[i] = directions[r]; //la direccion escogida la metemos en la lista
            directions[r] = temp;
        }//for

        foreach (var direction in directions) //recorremos todas las direcciones aleatorias, a partir de la que estamos nos movemos en la direccion aleatoria
        {
            int nx = x + direction.dx;
            int ny = y + direction.dy;

            if (nx >= 0 && ny >= 0 && nx < _width && ny < _heigth && !grid[nx, ny].isVisited) //compreobamos si la direccion esta dentro del laberinto y no esta visitadp
            {
                grid[x, y].RemoveWall(direction.wallA); //quitamos la pared en la que estamos
                grid[nx, ny].RemoveWall(direction.wallB); //quitamos la pared de destino
                GenerateMaze(nx, ny); //nos movemos en la direccion
            }//if
            //TERMNINA CUANDO TODAS LAS DIRECCIONES YA ESTAN VISITADAS Y ESTAN DENTRO DEL LABERINTO
        }//foreach


    }//GenerateMaze

    #endregion

    /// <summary>
    /// metodo para iniciar la regilla entera
    /// </summary>
    private void InitialGrid()
    {
        grid= new MazeCell[_width, _heigth];

        //recorremos la regilla
        for(int x =0; x<_width; x++)
        {
            for (int y=0; y<_heigth; y++)
            {
                Vector3 position= new Vector3(x* _cellSize,0,y*_cellSize);
                GameObject newCell= Instantiate(_cellPrefab, position, Quaternion.identity, transform);

                grid[x,y] =new MazeCell(x,y, newCell); //metemos las nuevas celdas

            }
        }
    }

}
