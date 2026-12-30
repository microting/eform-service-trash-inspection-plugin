// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microting.eFormTrashInspectionBase.Infrastructure.Data;
using Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities;
using Rebus.Handlers;
using ServiceTrashInspectionPlugin.Infrastructure.Helpers;
using ServiceTrashInspectionPlugin.Messages;

namespace ServiceTrashInspectionPlugin.Handlers;

public class eFormRetrievedHandler : IHandleMessages<eFormRetrieved>
{
    private readonly eFormCore.Core _sdkCore;
    private readonly TrashInspectionPnDbContext _dbContext;

    public eFormRetrievedHandler(eFormCore.Core sdkCore, DbContextHelper dbContextHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
        _sdkCore = sdkCore;
    }

#pragma warning disable 1998
    public async Task Handle(eFormRetrieved message)
    {
        Console.WriteLine("TrashInspection: We got a message : " + message.caseId);
        TrashInspectionCase trashInspectionCase = _dbContext.TrashInspectionCases.SingleOrDefault(x => x.SdkCaseId == message.caseId.ToString());
        if (trashInspectionCase != null)
        {
            Console.WriteLine("TrashInspection: The incoming case is a trash inspection related case");
            if (trashInspectionCase.Status < 77)
            {
                trashInspectionCase.Status = 77;
                await trashInspectionCase.Update(_dbContext);
            }

            TrashInspection trashInspection = _dbContext.TrashInspections.SingleOrDefault(x => x.Id == trashInspectionCase.TrashInspectionId);
            if (trashInspection != null)
            {
                if (trashInspection.Status < 77)
                {
                    trashInspection.Status = 77;
                    await trashInspection.Update(_dbContext);
                }    
            }
        }
    }
}