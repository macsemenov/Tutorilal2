using System.Collections;
using UnityEngine;

public class ApplePlant : Plant
{
    public override int Value => 10;

    private IEnumerator Start()
    {
        yield return Grow(foliage, growTime);
        Ready = true;
        while (true)
        {
            yield return SpawnFruits();
            yield return DropFruits();
            yield return new WaitForSeconds(2f);
            ClearFruit();
            GardenManager.Instance.Pay(Value);
        }
    }
}
