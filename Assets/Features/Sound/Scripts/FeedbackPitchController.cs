using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(MoreMountains.Feedbacks.MMF_Player))]
public class FeedbackPitchController : MonoBehaviour
{

   private MoreMountains.Feedbacks.MMF_Player _feedback;
   private int _step;
   private float _t;
   [SerializeField] private float timeOut = 0.5f;
   [SerializeField] private int maxStep = 5;
   [SerializeField] private float increaseValue = 0.15f;
   private void Awake()
   {
      _feedback = GetComponent<MoreMountains.Feedbacks.MMF_Player>();
      _feedback.Events.OnPlay.AddListener(Pitch);
   }

   private void OnDestroy()
   {
      _feedback.Events.OnPlay.RemoveListener(Pitch);
   }

   private void Pitch()
   {
      if (Time.time > _t + timeOut)
         _step = 0;

      _t = Time.time;
      var pitch = 1 + (_step * increaseValue);
      var soundFeedbacks = _feedback.GetFeedbackOfType<MoreMountains.Feedbacks.MMF_Sound>();
      soundFeedbacks.MinPitch = pitch;
      soundFeedbacks.MaxPitch = pitch;
      _step = Mathf.Clamp(_step + 1, 0, maxStep);
   }
}
