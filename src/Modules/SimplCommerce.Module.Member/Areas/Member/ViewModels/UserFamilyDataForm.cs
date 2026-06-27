using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SimplCommerce.Module.Core.Models;

namespace SimplCommerce.Module.Member.Areas.Member.ViewModels
{
    public class GetUserFamilyDataForm
    {
        public string ApiToken { get; set; }
    }

    public class BgGetUserFamilyDataForm
    {
        public int UserId { get; set; }
    }
    
    public class BgUserFamilyView
    {
        public long MilitaryUserId { get; set; }

        public long FamilyUserId { get; set; }

        public User FamilyUser { get; set; }

        public int Sort { get; set; }

        public string Phone { get; set; }

        public string Relationship { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public bool? IsDisplay { get; set; }

        public DateTimeOffset? LatestUpdatedOn { get; set; }

        public long? LatestUpdatedById { get; set; }

        public DateTimeOffset CreatedOn { get; set; }

        public long CreatedById { get; set; }

        public User CreatedBy { get; set; }

        public DateTime? RegistrationTime { get; set; }

        public string MilitaryNumber { get; set; }
    }

    public class AddUserFamilyDataForm
    {
        public string ApiToken { set; get; }

        public string Relationship { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public int Sort { get; set; }
    }

    public class DeleteUserFamilyDataForm
    {
        public string ApiToken { set; get; }

        public long FamilyUserId { get; set; }
    }

    public class EditUserFamilyDataForm
    {
        public string ApiToken { set; get; }

        public long Id { get; set; }

        public long FamilyUserId { get; set; }

        public string Relationship { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public int Sort { get; set; }
    }

    public class ResendFamilyForm
    {
        public string ApiToken { set; get; }

        public long Id { get; set; }

        public long FamilyUserId { get; set; }
    }
}
