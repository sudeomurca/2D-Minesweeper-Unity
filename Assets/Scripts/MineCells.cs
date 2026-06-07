
using UnityEngine;

public class MineCells : MonoBehaviour
{
    public int x;
    public int y;
    public int cellMineCount;
    public CreateGrid createGrid;
    private bool alreadyClicked;
    public bool bHasMine=false;

   
    void OnMouseDown() 
    {   
        
        if(!alreadyClicked)
        {
            if(bHasMine)
            {
                Debug.Log("Game Over..");
            }    
            else
            {
                Debug.Log("just clicked");
                Debug.Log("Ben " + x + "," + y + " karesiyim"); 
            
                //FindFirstObjectByType<CreateGrid>().CheckNeighbour(x, y);
                createGrid.CheckNeighbour(x,y);
            
                alreadyClicked = true;
            }
        }    
        else
        {
            Debug.Log("already clicked");
        }
    
    }

    
}
