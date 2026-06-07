using TMPro;
using UnityEngine;

public class CreateGrid : MonoBehaviour
{
    private MineCells instance;

    public GameObject prefabMineCell;
    private GameObject [,] cells = new GameObject [8,8]; 

    private int yCount = 8;
    private int xCount = 8;
    private int prefabSize = 2;
    private int mineCount = 10;
    
    
    
    void Start()
    {
       CreateGrids();
       CreateMines();
       
  
    }
    

    void CreateMines()
        {
            for(int i=0;i<mineCount;i++)
        {
            int randomX=Random.Range(0,xCount);
            int randomY=Random.Range(0,yCount);
            if(cells[randomX,randomY].GetComponent<MineCells>().bHasMine)
            {
                
                i--;
            }
                
            else
                cells[randomX,randomY].GetComponent<MineCells>().bHasMine= true;
                cells[randomX,randomY].GetComponent<SpriteRenderer>().color=Color.red;
            
        }
        }

    void CreateGrids()
        {
            for(int y=0;y<yCount;y++)
        {
            int yValue = prefabSize*(y-yCount/2);

            for(int x=0;x<xCount;x++)
            {
                int xValue = prefabSize*(x-xCount/2);
                GameObject cell=Instantiate(prefabMineCell,new Vector2(xValue,yValue),Quaternion.identity);
                cells[x,y] = cell;
                cells[x,y].GetComponent<MineCells>().x=x;
                cells[x,y].GetComponent<MineCells>().y=y;
                cells[x,y].GetComponent<MineCells>().createGrid = this;
        
            }
        }
        }
    public void CheckNeighbour(int x, int y)
        {
            for(int i=-1;i<2;i++)
            {
                for(int j=-1;j<2;j++)
                {
                    if(i==0 && j==0 || x+i>=xCount || x+i<0 ||  y+j>=yCount || y+j<0 )
                    continue;
                    else
                    {
                        if(cells[x+i,y+j].GetComponent<MineCells>().bHasMine==true)
                        {
                            cells[x,y].GetComponent<MineCells>().cellMineCount++;
                        }
                    }
                }
        }
        cells[x,y].GetComponentInChildren<TextMeshPro>().text = 
        cells[x,y].GetComponent<MineCells>().cellMineCount.ToString();
        
        
        }
}
