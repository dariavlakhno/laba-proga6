using System;

namespace GameLab.Lab5
{
    public abstract class AbstractDamageHandler
    {
        protected AbstractDamageHandler _next;

        public void SetNext(AbstractDamageHandler next)
        {
            _next = next;
        }

        public virtual int Handle(int damage)
        {
            if (_next != null)
            {
                return _next.Handle(damage);
            }

            return damage;
        }
    }
    public class InvulnerabilityDamageHandler : AbstractDamageHandler
    {
        public override int Handle(int damage)
        {
            // Полная неуязвимость
            return 0;
        }
    }
    public class BarrierDamageHandler : AbstractDamageHandler
    {
        private int _barrierHealth;

        public BarrierDamageHandler(int barrierHealth)
        {
            _barrierHealth = barrierHealth;
        }

        public override int Handle(int damage)
        {
            if (_barrierHealth > 0)
            {
                if (damage >= _barrierHealth)
                {
                    int remainingDamage = damage - _barrierHealth;
                    _barrierHealth = 0;

                    if (remainingDamage > 0 && _next != null)
                    {
                        return _next.Handle(remainingDamage);
                    }

                    return remainingDamage;
                }
                else
                {
                    _barrierHealth -= damage;
                    return 0;
                }
            }

            return base.Handle(damage);
        }
    }
    public class BuffDebuffDamageHandler : AbstractDamageHandler
    {
        private readonly float _multiplier;

        public BuffDebuffDamageHandler(float multiplier)
        {
            _multiplier = multiplier;
        }

        public override int Handle(int damage)
        {
            int modifiedDamage = (int)Math.Round(damage * _multiplier);
            return base.Handle(modifiedDamage);
        }
    }
}