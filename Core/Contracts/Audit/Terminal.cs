namespace Directorate.Health.Audit.Core.Contracts.Audit;

/// <summary>
/// Information about the computer terminal that hosts the software requesting the data about the patient.
/// </summary>
public class Terminal
{
    /// <summary>
    /// The name of the company or place of business that owns or operates this terminal.
    /// For mobile units, such as ambulances, the operator should be used here, ex. “Slökkvilið höfuðborgarsvæðissins” or “HSU” etc...
    /// </summary>
    /// <example>LSH</example>
    public string Location { get; set; }

    /// <summary>
    /// The name or identifier of the department that this terminal belongs to.
    /// </summary>
    /// <example>Bráðamóttaka</example>
    public string Department { get; set; }

    /// <summary>
    /// If applicable, the department unit that this terminal belongs to.
    /// For mobile operating units such as ambulances the call sign of the ambulance can be used, such as "501".
    /// For automatic or scheduled jobs that are not operated by a human then the name of the computer system or the name of the database should be used here
    /// </summary>
    /// <example>Eitrunarmiðstöð</example>
    public string Unit { get; set; }

    /// <summary>
    /// Unique identifier or name of the computer terminal or device running the software.
    /// For mobile operating devices, such as ambulances, use the IMEI number of the mobile device.
    /// For automatic or scheduled jobs, use the name of the automatic job as it is stored in the software system, ex. hsu\database_proc, "scheduled_nightly_job_clean_db" etc...
    /// </summary>
    /// <example> “Móttökutölva” or “LS-OD-6564654”</example>
    public string DeviceId { get; set; }
}
