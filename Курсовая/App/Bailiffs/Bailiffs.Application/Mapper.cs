using Bailiffs.Application.DTO;
using Bailiffs.Domain;

namespace Bailiffs.Application
{
    public static class Mapper
    {
        public static BailiffDto MapToDto(Bailiff b)
        {
            return new BailiffDto
            {
                Id = b.Id,
                Name = b.Name,
                Rank = b.Rank,
                Department = b.Department,
                IsActive = b.IsActive
            };
        }

        public static DebtorDto MapToDto(Debtor d)
        {
            return new DebtorDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Passport = d.Passport,
                Address = d.Address,
                Phone = d.Phone,
                IsActive = d.IsActive
            };
        }

        public static DebtorPropertyDto MapToDto(DebtorProperty dp)
        {
            return new DebtorPropertyDto
            {
                Id = dp.Id,
                Debtor = dp.Debtor != null ? dp.Debtor.FullName : string.Empty,
                PropertyType = dp.PropertyType,
                Description = dp.Description,
                EstimatedValue = dp.EstimatedValue,
                IsArrested = dp.IsArrested
            };
        }

        public static EnforcementActionDto MapToDto(EnforcementAction ea)
        {
            return new EnforcementActionDto
            {
                Id = ea.Id,
                Case = ea.Case != null ? ea.Case.CaseNumber : string.Empty,
                ActionDate = ea.ActionDate.ToString("yyyy-MM-dd"),
                ActionType = ea.ActionType,
                Description = ea.Description,
                Result = ea.Result
            };
        }

        public static EnforcementCaseDto MapToDto(EnforcementCase ec)
        {
            return new EnforcementCaseDto
            {
                Id = ec.Id,
                Debtor = ec.Debtor != null ? ec.Debtor.FullName : string.Empty,
                Bailiff = ec.Bailiff != null ? ec.Bailiff.Name : string.Empty,
                CaseNumber = ec.CaseNumber,
                CaseDate = ec.CaseDate.ToString("yyyy-MM-dd"),
                DebtAmount = ec.DebtAmount,
                Status = ec.Status
            };
        }

        public static Bailiff MapToEntity(BailiffCreateUpdateDto dto)
        {
            return new Bailiff
            {
                Name = dto.Name,
                Rank = dto.Rank,
                Department = dto.Department,
                IsActive = dto.IsActive
            };
        }

        public static Debtor MapToEntity(DebtorCreateUpdateDto dto)
        {
            return new Debtor
            {
                FullName = dto.FullName,
                Passport = dto.Passport,
                Address = dto.Address,
                Phone = dto.Phone,
                IsActive = dto.IsActive
            };
        }

        public static DebtorProperty MapToEntity(DebtorPropertyCreateUpdateDto dto)
        {
            return new DebtorProperty
            {
                DebtorId = dto.DebtorId,
                PropertyType = dto.PropertyType,
                Description = dto.Description,
                EstimatedValue = dto.EstimatedValue,
                IsArrested = dto.IsArrested
            };
        }

        public static EnforcementAction MapToEntity(EnforcementActionCreateUpdateDto dto)
        {
            return new EnforcementAction
            {
                CaseId = dto.CaseId,
                ActionDate = dto.ActionDate,
                ActionType = dto.ActionType,
                Description = dto.Description,
                Result = dto.Result
            };
        }

        public static EnforcementCase MapToEntity(EnforcementCaseCreateUpdateDto dto)
        {
            return new EnforcementCase
            {
                DebtorId = dto.DebtorId,
                BailiffId = dto.BailiffId,
                CaseNumber = dto.CaseNumber,
                CaseDate = dto.CaseDate,
                DebtAmount = dto.DebtAmount,
                Status = dto.Status
            };
        }
    }
}
