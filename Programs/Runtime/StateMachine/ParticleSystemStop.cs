// (c) Copyright HutongGames, LLC 2020. All rights reserved.

using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
    public class ParticleSystemStop : ComponentAction<ParticleSystem>
    {
        [RequiredField]
        [Tooltip("The GameObject with the ParticleSystem.")]
        [CheckForComponent(typeof(ParticleSystem))]
        public FsmOwnerDefault gameObject;

        [Tooltip("Play ParticleSystems on all child GameObjects too.")]
        public FsmBool withChildren;

        [Tooltip("''With Children'' can be quite expensive since it has to find Particle Systems in all children. " +
                 "If the hierarchy doesn't change, use Cache Children to speed this up.")]
        public FsmBool cacheChildren;

        [Tooltip("Destroy the GameObject when the ParticleSystem has finished playing. " +
                 "'With Children' means all child particle systems also need to finish.")]
        public FsmBool destroyOnFinish;

        private GameObject go;
        private ParticleSystem[] childParticleSystems;

        public override void Reset()
        {
            gameObject = null;
            withChildren = null;
            cacheChildren = null;
            destroyOnFinish = null;
        }

        public override void Awake()
        {
            if (!withChildren.Value || !cacheChildren.Value) return;

            go = Fsm.GetOwnerDefaultTarget(gameObject);
            if (UpdateCache(go))
            {
                childParticleSystems = go.GetComponentsInChildren<ParticleSystem>();
            }
        }

        public override void OnEnter()
        {
            DoParticleSystemStop();

            if (!destroyOnFinish.Value)
            {
                Finish();
            }
        }

        public override void OnUpdate()
        {
            if (withChildren.Value && cacheChildren.Value)
            {
                if (cachedComponent.IsAlive(false)) return;
                for (var i = 0; i < childParticleSystems.Length; i++)
                {
                    var system = childParticleSystems[i];
                    if (system != null)
                        if (system.IsAlive(false))
                            return;
                }
            }
            else
            {
                if (cachedComponent.IsAlive(withChildren.Value))
                {
                    return;
                }
            }

            Object.Destroy(go);
            Finish();
        }

        private void DoParticleSystemStop()
        {
            go = Fsm.GetOwnerDefaultTarget(gameObject);
            if (!UpdateCache(go)) return;

            if (withChildren.Value && cacheChildren.Value)
            {
                cachedComponent.Stop(false);
                for (var i = 0; i < childParticleSystems.Length; i++)
                {
                    var system = childParticleSystems[i];
                    if (system != null)
                        system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
                }
            }
            else
            {
                cachedComponent.Stop(withChildren.Value, ParticleSystemStopBehavior.StopEmitting);
            }
        }

    }

}
