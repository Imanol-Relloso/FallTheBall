using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using DG.Tweening;

public class BallDeath : MonoBehaviour
{
    private BallMovement  ballMovement;
    private BallSpeed ballSpeed;
    private BallShadow ballShadow;
    
    private Vector3 ballScale;
    private Collider coll;
    private Rigidbody rb;
    
    [Header("Death settings")]
    [SerializeField] 
    private float yScale = 0.1f;
    [SerializeField]
    private float deathTime = 0.5f;
    [SerializeField]
    private Ease deathEase = Ease.OutQuad;
    
    [SerializeField]
    private float InvulnerableTime = 0.2f;
    private bool isInvulnerable;

    private bool isDeath;
    private void OnEnable()
    {
        Init();
    }

    private void Init()
    {
        ballMovement = transform.GetComponent<BallMovement>();
        ballSpeed = transform.GetComponent<BallSpeed>();
        ballShadow = transform.GetComponent<BallShadow>();
        ballScale = transform.localScale;
        coll = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    public void Death()
    {
        if(isInvulnerable || isDeath) return;
        
        //Congelo movimiento
        ballMovement.FreezeMovement();
        
        //Desactiva la colision y gravedad para que la animacion funcione 
        coll.enabled = false;
        rb.useGravity = false;
        ballSpeed.SetSpeed(0);
        ballShadow.DeleteShadow();
        
        //Animacion de muerte
        transform.DOScaleY(yScale, deathTime).SetEase(deathEase);
        transform.DOMoveY(transform.position.y - ballScale.y/2, deathTime).SetEase(deathEase);
        
        isDeath = true;
    }

    public IEnumerator Invulnerable()
    {
        isInvulnerable = true;
        
        yield return new WaitForSeconds(InvulnerableTime);
        
        ballShadow.ShadowRaycast();
        
        isInvulnerable = false;
    }

    public void Reset()
    {
        //Reseteo la escala
        transform.localScale = ballScale;
        
        //Activa la colision y gravedad
        coll.enabled = true;
        rb.useGravity = true;
        
        //Reinicio la bola
        ballMovement.ResetBall();
        ballMovement.CanMove();
        
        ballSpeed.SetPassedGrids(0);
        
        isDeath = false;
    }

    public bool IsDeath()
    {
        return isDeath;
    }
}
