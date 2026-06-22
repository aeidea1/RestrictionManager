namespace RestrictionManager.Models
{
    /// <summary>
    /// PerUser — ограничение применяется к конкретной учётной записи (ветка HKEY_CURRENT_USER).
    /// Machine — ограничение действует на весь компьютер сразу, для всех учётных записей (HKEY_LOCAL_MACHINE).
    /// </summary>
    public enum RestrictionScope
    {
        PerUser,
        Machine
    }
}
