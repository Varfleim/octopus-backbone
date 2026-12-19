using Leopotam.EcsProto;

namespace GBB.Scripting
{
    public class D_CachedValue<TValue>
    {
        private int tick = -1;

        private readonly object valueLock = new();

        private TValue value;

        public TValue Value_Get(
            ADM_DataValue_CacheableGlobal<TValue> cacheableValue)
        {
            //Блокируем значение
            lock(valueLock)
            {
                //Если тик не текущий
                if(tick != TimeTickSystem.Tick)
                {
                    //Обновляем тик
                    tick = TimeTickSystem.Tick;

                    //Обновляем значение
                    value = cacheableValue.Value_Get_Internal();
                }
            }

            //Возвращаем значение
            return value;
        }

        public TValue Value_Get(
            ADM_DataValue_CacheableEntity<TValue> cacheableValue, 
            in ProtoEntity entity)
        {
            //Блокируем значение
            lock(valueLock)
            {
                //Если тик не актуален
                if(tick != TimeTickSystem.Tick)
                {
                    //Обновляем тик
                    tick = TimeTickSystem.Tick;

                    //Обновляем значение
                    value = cacheableValue.Value_Get_Internal(in entity);
                }
            }

            //Возвращаем значение
            return value;
        }
    }
}
