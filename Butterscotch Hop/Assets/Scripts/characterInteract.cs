using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class characterInteract : MonoBehaviour
{
    public string powerUp = "None"; //lets us know which power up our rabbit has
    public int maxPowerSteps;
    private int powerTimer; //timer on the powers our rabbit has 
    public bool tileCheck()
    {
        checkEdible();
        checkWarp();
        if (checkPassable() && checkPushable(this.GetComponent<characterMove>().playerTile()))
        {
            checkPower();
            return true;
        } 
        return false;
    }
    public void checkEdible()
    {
        if (this.GetComponent<characterMove>().playerTile().isEdible())
        { gainPower(this.GetComponent<characterMove>().playerTile()); }
    }
    public bool checkPassable()
    {
        if (this.GetComponent<characterMove>().playerTile().isImpassible()) //if the space is not enterable
            return false;
        return true;
    }
    public void checkWarp()
    {
        if (this.GetComponent<characterMove>().playerTile().isWarp())
        {
            if (this.GetComponent<characterMove>().playerTile().obj.GetComponent<burrowWarp>().nextBurrow != null
                && this.GetComponent<characterMove>().playerTile().obj.GetComponent<burrowWarp>().nextBurrow != this.GetComponent<characterMove>().playerTile().obj)
            {
                warpPlayer(this.GetComponent<characterMove>().playerTile().obj);
            }

        }
    }

    public bool checkPower(string power) //check which power rabbit has
    {
        if (power == powerUp)
            return true;
        return false;
    }

    public bool checkPower() //check if rabbit still has its power, update powerTimer
    {
        if (powerTimer <= 0)
        {
            resetPower();
            return false;
        }
        powerTimer -= 1;
        return true;
    }
    public bool checkPushable(editTiles currTile)
    {

        if (currTile.isPushable() && checkPower("Push"))//if the current tile has a pushable object on it
        {
            Vector2 pushPos = currTile.GetComponent<editTiles>().getPos();
            int pushDir = this.GetComponent<characterMove>().charDir;

            if (pushDir == 1)//up 
            {
                pushPos.y += 1;
            }
            else if (pushDir == 2) // right
            {
                pushPos.x += 1;
            }
            else if (pushDir == 3) //down
            {
                pushPos.y -= 1;
            }
            else //left
            {
                pushPos.x -= 1;
            }

            GameObject nextTile = currTile.getLevel().GetComponent<grid_creation>().getTile(pushPos);

            if (!nextTile)
                return false;
            else if (checkPushable(nextTile.GetComponent<editTiles>()))
                pushObject(currTile, nextTile.GetComponent<editTiles>(), pushPos); //push the object
            else //failed to push the object
                return false;
        }
        else if (currTile.hasObject) //the current tile has an object that is not pushable on it
        {
            return false;
        }
 
        return true; //end of recursive function
    }
    public void pushObject(editTiles currTile, editTiles nextTile, Vector2 pushPos)
    {
 
        int objNum = currTile.GetComponent<editTiles>().deleteObject(); // delete the object on the current tile

        if (nextTile.getTileType() == "Water")
            nextTile.getLevel().GetComponent<grid_creation>().changeTile(pushPos,GameObject.Find("RockyWaterTile"));
        else
            nextTile.addObject(objNum); //add the object on the next tile

    }
    public void warpPlayer(GameObject burrow)
    {
        this.transform.parent = burrow.GetComponent<burrowWarp>().nextBurrow.GetComponent<burrowWarp>().getLevel().transform;
        this.GetComponent<characterMove>().currLevel = burrow.GetComponent<burrowWarp>().nextBurrow.GetComponent<burrowWarp>().levelNum;
        this.GetComponent<characterMove>().movePlayer(burrow.GetComponent<burrowWarp>().nextBurrow.transform.localPosition);
        resetPower();
    } 

    public void gainPower(editTiles currTile) //get the power from eating the vegetable / food
    {
        powerUp = currTile.getObj().GetComponent<foodPower>().getPower();
        powerTimer = maxPowerSteps;
        currTile.deleteObject();
        //find which power corresponds to that food
        //set powerUp to that string
        //set powerTimer to max
        //delete food object

    }

    public void resetPower()
    {
        powerUp = "None";
        powerTimer = 0;
    }

}
