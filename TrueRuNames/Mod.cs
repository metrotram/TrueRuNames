using Colossal.Entities;
using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using Game.UI;
using System.Collections.Generic;
using System.Reflection;
using Unity.Entities;

namespace TrueRuNames
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(TrueRuNames)}.{nameof(Mod)}").SetShowsErrorsInUI(false);

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            try
            {
                // Используем world напрямую из updateSystem
                var nameSystem = updateSystem.World.GetOrCreateSystemManaged<NameSystem>();

                // Достаем скрытое поле через Рефлексию
                var field = typeof(NameSystem).GetField("m_CollectionSizes", BindingFlags.NonPublic | BindingFlags.Instance);

                if (field != null)
                {
                    var sizes = field.GetValue(nameSystem) as Dictionary<string, int>;

                    if (sizes != null)
                    {
                        // Твои точные лимиты
                        sizes["Assets.CITIZEN_NAME_MALE"] = 100;
                        sizes["Assets.CITIZEN_NAME_FEMALE"] = 100;
                        sizes["Assets.CITIZEN_SURNAME_MALE"] = 141;
                        sizes["Assets.CITIZEN_SURNAME_FEMALE"] = 141;
                        sizes["Assets.CITIZEN_SURNAME_HOUSEHOLD"] = 141;
                        sizes["Assets.ANIMAL_NAME_DOG"] = 50;
                        sizes["Assets.CITY_NAME"] = 1149;
                        sizes["Assets.DISTRICT_NAME"] = 1073;
                        sizes["Assets.ALLEY_NAME"] = 269;
                        sizes["Assets.STREET_NAME"] = 2001;
                        sizes["Assets.HIGHWAY_NAME"] = 109;
                        sizes["Assets.BRIDGE_NAME"] = 109;
                        sizes["Assets.DAM_NAME"] = 109;

                        log.Info("TrueRuNames: Лимиты успешно применены!");
                    }
                }
            }
            catch (System.Exception ex)
            {
                log.Error($"TrueRuNames: Ошибка: {ex.Message}");
            }
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
        }
    }
}