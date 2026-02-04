using Acds.Core.Data;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Acds.Core.AccessManagement.Users
{
	public class User : IdentityUser, IEntity<string>
	{
		[Key]
		public override string Id { get; set; }
		public Guid? UserGuid { get; set; }
		public User() { }
		public User(string username, string surname, string firstname, string middlename, string email, string phoneNo, bool isSystemAcct, string createdBy)
		{
			this.UserName = username;
			this.Surname = surname;
			this.Firstname = firstname;
			this.Middlename = middlename;
			this.Email = this.EmailToRevalidate = email;
			this.PhoneNumber = phoneNo;
			this.IsSystemAccount = isSystemAcct;

			this.SystemName = this.NormalizedUserName = username.ToUpper();
			this.NormalizedEmail = email.ToUpper();
			this.Created = this.Updated = DateTime.Now;

			this.EmailConfirmed = false;
			this.PhoneNumberConfirmed = false;
			this.LastIpAddress = "";
			this.CreatedBy = this.LastModifiedBy = createdBy;
			this.UserGuid = Guid.NewGuid();
			this.Id = this.UserGuid.ToString();
		}
		public override string UserName { get; set; }
		public override string? NormalizedUserName { get; set; }
		public string? Firstname { get; set; }
		public string? Middlename { get; set; }
		public string Surname { get; set; }
		public string SystemName { get; set; }
		public string LastIpAddress { get; set; }
		public override string? Email { get; set; }
		public override string? NormalizedEmail { get; set; }
		public override bool EmailConfirmed { get; set; }
		public override string PhoneNumber { get; set; }
		public override bool PhoneNumberConfirmed { get; set; } = false;
		public bool IsSystemAccount { get; set; } = false;
		public bool RequireReLogin { get; set; } = false;
		public int FailedLoginAttempts { get; set; } = 0;

		public int PasswordLifetime { get; set; } = 0;
		public override string? PasswordHash { get; set; }
		public bool UnduplicatedPasswordsNumber { get; set; } = false;
		public int PasswordRecoveryLinkDaysValid { get; set; } = 0;
		public int FailedPasswordAllowedAttempts { get; set; } = 0;
		public int FailedPasswordLockoutMinutes { get; set; } = 0;

		public string EmailToRevalidate { get; set; }
		public bool Active { get; set; } = false;
		public override bool LockoutEnabled { get; set; } = false;
		public bool LockedOut { get; set; } = false;
		public override DateTimeOffset? LockoutEnd { get; set; }
		public bool Deleted { get; set; } = false;
		public DateTime? LastActivityDate { get; set; }
		public DateTime? LastLoginDateUtc { get; set; }
		public DateTime? CannotLoginUntilDateUtc { get; set; }
		public DateTime Created { get; set; }
		public DateTime Updated { get; set; }
		public string CreatedBy { get; set; }
		public string LastModifiedBy { get; set; }
		[Timestamp] public byte[] RowVersion { get; set; }
		//       Id
		//UserName
		//NormalizedUserName
		//EmailConfirmed
		//PhoneNumberConfirmed
		//TwoFactorEnabled
		//LockoutEnabled
		//AccessFailedCount

		//Email
		//NormalizedEmail
		//PasswordHash
		//SecurityStamp
		//PhoneNumber
		//LockoutEnd DateTimeOffset?
		public string FullNames
		{
			get
			{
				var names = this.Surname + ", ";
				names += this.Firstname == null ? "" : this.Firstname + " ";
				names += this.Middlename == null ? "" : this.Middlename;
				return names;
			}

		}

	}
}
