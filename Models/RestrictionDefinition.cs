using System;
using Microsoft.Win32;

namespace RestrictionManager.Models
{
    /// <summary>
    /// Описывает одно ограничение: что оно делает и как им управлять (поставить / снять / проверить).
    /// Для ограничений с RestrictionScope.PerUser в Apply/Remove/IsApplied передаётся корень куста
    /// реестра нужного пользователя (аналог HKEY_CURRENT_USER именно этого человека).
    /// Для RestrictionScope.Machine этот параметр не используется (работа идёт прямо с HKEY_LOCAL_MACHINE).
    /// </summary>
    public class RestrictionDefinition
    {
        public string Id { get; }
        public string DisplayName { get; }
        public string Description { get; }
        public RestrictionScope Scope { get; }

        /// <summary>
        /// true — для ограничений, у которых нет «политики», блокирующей саму возможность отката
        /// (например, обычное пользовательское значение реестра, не защищённое от ручного изменения).
        /// Для таких значение переустанавливается фоновой задачей при входе и каждые 30 минут.
        /// </summary>
        public bool RequiresReenforcement { get; }

        private readonly Action<RegistryKey?> _apply;
        private readonly Action<RegistryKey?> _remove;
        private readonly Func<RegistryKey?, bool> _isApplied;

        public RestrictionDefinition(
            string id,
            string displayName,
            string description,
            RestrictionScope scope,
            bool requiresReenforcement,
            Action<RegistryKey?> apply,
            Action<RegistryKey?> remove,
            Func<RegistryKey?, bool> isApplied)
        {
            Id = id;
            DisplayName = displayName;
            Description = description;
            Scope = scope;
            RequiresReenforcement = requiresReenforcement;
            _apply = apply;
            _remove = remove;
            _isApplied = isApplied;
        }

        public void Apply(RegistryKey? userRoot) => _apply(userRoot);
        public void Remove(RegistryKey? userRoot) => _remove(userRoot);
        public bool IsApplied(RegistryKey? userRoot) => _isApplied(userRoot);
    }
}
