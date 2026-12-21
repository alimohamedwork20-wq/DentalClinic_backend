using DentalClinic.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace DentalClinic.Permissions;

public class DentalClinicPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(DentalClinicPermissions.GroupName);

        #region Patients
        var patientGroup = context.AddGroup(DentalClinicPermissions.Patients, L("Permission:Patients"));
        patientGroup.AddPermission(DentalClinicPermissions.CreateUpdatePatient, L("Permission:CreateUpdatePatient"));
        patientGroup.AddPermission(DentalClinicPermissions.DeletePatient, L("Permission:DeletePatient"));
        patientGroup.AddPermission(DentalClinicPermissions.GetPatient, L("Permission:GetPatient"));
        patientGroup.AddPermission(DentalClinicPermissions.ListPatients, L("Permission:ListPatients"));
        #endregion

        #region Doctors
        var doctorGroup = context.AddGroup(DentalClinicPermissions.Doctors, L("Permission:Doctors"));
        doctorGroup.AddPermission(DentalClinicPermissions.CreateUpdateDoctor, L("Permission:CreateUpdateDoctor"));
        doctorGroup.AddPermission(DentalClinicPermissions.DeleteDoctor, L("Permission:DeleteDoctor"));
        doctorGroup.AddPermission(DentalClinicPermissions.GetDoctor, L("Permission:GetDoctor"));
        doctorGroup.AddPermission(DentalClinicPermissions.ListDoctors, L("Permission:ListDoctors"));
        #endregion

        #region Specialties
        var specialtyGroup = context.AddGroup(DentalClinicPermissions.Specialties, L("Permission:Specialties"));
        specialtyGroup.AddPermission(DentalClinicPermissions.CreateUpdateSpecialty, L("Permission:CreateUpdateSpecialty"));
        specialtyGroup.AddPermission(DentalClinicPermissions.DeleteSpecialty, L("Permission:DeleteSpecialty"));
        specialtyGroup.AddPermission(DentalClinicPermissions.GetSpecialty, L("Permission:GetSpecialty"));
        specialtyGroup.AddPermission(DentalClinicPermissions.ListSpecialties, L("Permission:ListSpecialties"));
        #endregion

        //Define your own permissions here. Example:
        //myGroup.AddPermission(DentalClinicPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<DentalClinicResource>(name);
    }
}
