// <copyright file = "AssemblyInfo.cs" company = "TJTECHY">
//     Copyright (c) TJTECHY.All rights reserved.
// EcommerceMicroservicesDotNet
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
//Ensures that tests in this assembly are not run in parallel, which can be important for tests that share state or resources.

[assembly: CollectionBehavior(DisableTestParallelization = true)]
