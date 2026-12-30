using UnityEngine;

public class ItemCollactableCoin : ItemCollactableBase
{

    public Collider collider;
    public bool collect = false;
    public float lerp = 5f;
    public float minDistance = 1f;


    private void Start() {
        
        //CoinsAnimationManager.Instance.RegisterCoin(false);

    }


    protected override void OnCollect() {

        base.OnCollect();
        collider.enabled = false;
        collect = true;
        //PlayerController.Instance.Bounce();
    }


    protected override void Collect() {
        
        OnCollect();
    }

    private void HideItens()
    {
        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = false;
    }

    private void Update() {
        
        if(collect) {
            transform.position = Vector3.Lerp(transform.position, PlayerController.Instance.transform.position, lerp * Time.deltaTime);

            if(Vector3.Distance(transform.position, PlayerController.Instance.transform.position) < minDistance) {

                HideItens();
                Destroy(gameObject);
            }
        }
    }
}
