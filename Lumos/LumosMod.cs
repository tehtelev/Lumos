using HarmonyLib;
using Lumos.Core;
using System;

using Vintagestory.API.Common;

namespace Lumos;

/// <summary>Точка входа мода: регистрирует Harmony-патчи Lumos.</summary>
public class LumosMod : ModSystem
{
    private Harmony? _harmony;

    /// <summary>Регистрирует Harmony-патчи при старте мода.</summary>
    public override void Start(ICoreAPI api)
    {
        // Start может вызваться повторно без Dispose.
        if (_harmony is not null || Harmony.HasAnyPatches("lumos"))
        {
            return;
        }

        _harmony = new Harmony("lumos");

        try
        {
            // Применяем патчи текущей сборки.
            _harmony.PatchAll();
            api.Logger.Notification("[Lumos] All patches applied successfully.");
        }
        catch (Exception ex)
        {
            api.Logger.Error("[Lumos] Failed to apply patches: {0}", ex.ToString());
        }
    }

    /// <summary>Снимает патчи и очищает кэши при выгрузке мода.</summary>
    public override void Dispose()
    {
        // Очищаем кэши.
        LumosChunkIlluminator.ClearCaches();

        // Очищаем кэш профилей микроблоков.
        MicroblockLightCache.Clear();

        // Снимаем Harmony-патчи.
        _harmony?.UnpatchAll("lumos");
        _harmony = null;

        base.Dispose();
    }
}
