namespace DentalClinic.Permissions;

public static class DentalClinicPermissions
{
    public const string GroupName = "DentalClinic";

    #region Patients
    public const string Patients = GroupName + ".Patients";
    public const string CreateUpdatePatient = Patients + ".CreateUpdate";
    public const string DeletePatient = Patients + ".Delete";
    public const string GetPatient = Patients + ".Get";
    public const string ListPatients = Patients + ".List";
    #endregion


    #region Doctors
    public const string Doctors = GroupName + ".Doctors";
    public const string CreateUpdateDoctor = Doctors + ".CreateUpdate";
    public const string DeleteDoctor = Doctors + ".Delete";
    public const string GetDoctor = Doctors + ".Get";
    public const string ListDoctors = Doctors + ".List";
    #endregion


    #region Specialties
    public const string Specialties = GroupName + ".Specialties";
    public const string CreateUpdateSpecialty = Specialties + ".CreateUpdate";
    public const string DeleteSpecialty = Specialties + ".Delete";
    public const string GetSpecialty = Specialties + ".Get";
    public const string ListSpecialties = Specialties + ".List";
    #endregion
    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}