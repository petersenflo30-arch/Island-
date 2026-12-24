using UnityEngine;

namespace IslandEmpire {
    public class IslandCamera : MonoBehaviour {
        Vector3 focus = Vector3.zero;
        float distance = 22f, yaw = 0f, pitch = 42f;
        Vector2 last;
        bool dragging;
        void LateUpdate() {
            if (Input.touchCount == 1) {
                Touch t=Input.GetTouch(0);
                if (t.phase==TouchPhase.Began) { last=t.position; dragging=true; }
                if (t.phase==TouchPhase.Moved && dragging && !IslandUI.PointerOverUI) {
                    Vector2 d=t.position-last; yaw += d.x*.18f; pitch=Mathf.Clamp(pitch-d.y*.12f,20,78); last=t.position;
                }
            } else if (Input.touchCount >= 2) {
                Touch a=Input.GetTouch(0), b=Input.GetTouch(1);
                Vector2 prevA=a.position-a.deltaPosition, prevB=b.position-b.deltaPosition;
                float oldDist=Vector2.Distance(prevA,prevB), newDist=Vector2.Distance(a.position,b.position);
                distance=Mathf.Clamp(distance+(oldDist-newDist)*.025f,9,38);
                Vector2 avg=(a.deltaPosition+b.deltaPosition)*.5f;
                focus -= transform.right*avg.x*.018f; focus -= transform.up*avg.y*.018f;
                dragging=false;
            } else {
                dragging=false;
                if (Input.GetMouseButtonDown(0)) last=Input.mousePosition;
                if (Input.GetMouseButton(0) && !IslandUI.PointerOverUI) {
                    Vector2 p=Input.mousePosition, d=p-last;
                    yaw+=d.x*.18f; pitch=Mathf.Clamp(pitch-d.y*.12f,20,78); last=p;
                }
                distance=Mathf.Clamp(distance-Input.GetAxis("Mouse ScrollWheel")*8f,9,38);
            }
            Quaternion rot=Quaternion.Euler(pitch,yaw,0);
            transform.position=focus+rot*new Vector3(0,0,-distance);
            transform.rotation=rot;
        }
    }
}
