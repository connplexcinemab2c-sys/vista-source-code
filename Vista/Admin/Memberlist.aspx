<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="true" CodeFile="Memberlist.aspx.cs" Inherits="Admin_Memberlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .btn.btn-info {
            padding: .15rem .2rem;
            font-size: .575rem;
            line-height: 1.3;
            border-radius: 0.2rem;
        }

        .btn-group-sm > .btn, .btn-sm {
            padding: .15rem .2rem;
            font-size: .575rem;
            line-height: 1.3;
            border-radius: 0.2rem;
        }

        .pagination {
            display: -ms-flexbox;
            display: flex;
            padding-left: 0;
            list-style: none;
            border-radius: .25rem;
            float: right;
        }

        .bg-green, .callout.callout-success, .alert-success, .label-success, .modal-success .modal-body {
            background-color: #00a65a !important;
        }

        .label {
            display: inline;
            padding: .2em .6em .3em;
            font-size: 75%;
            font-weight: 700;
            line-height: 1;
            color: #fff;
            text-align: center;
            white-space: nowrap;
            vertical-align: baseline;
            border-radius: .25em;
        }
        bg-green, .callout.callout-warning, .alert-warning, .label-warning, .modal-warning .modal-body {
            background-color: #c69500 !important;
        }

        .label {
            display: inline;
            padding: .2em .6em .3em;
            font-size: 75%;
            font-weight: 700;
            line-height: 1;
            color: #fff;
            text-align: center;
            white-space: nowrap;
            vertical-align: baseline;
            border-radius: .25em;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1 class="m-0 text-dark"><small>Manage Member</small></h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="index.html">Home</a></li>
                            <li class="breadcrumb-item">Member List</li>
                        </ol>
                    </div>
                    <!-- /.col -->
                </div>
                <!-- /.row -->
            </div>
            <!-- /.container-fluid -->
        </div>
        <!-- /.content-header -->

        <!-- Main content -->
        <section class="content">
            <div class="row" style="font-size: 0.75rem;">
                <div class="col-12">
                    <div class="card">
                        <div class="card-header">
                            <h3 class="card-title">Member List</h3>
                            <div class="input-group-append">
                                <ul class="nav nav-pills ml-auto">
                                    <li>
                                        <button type="button" class="btn btn-block btn-primary btn-xs" data-toggle="modal" data-target="#modal-default">Add New Member</button>
                                    </li>
                                </ul>
                            </div>
                        </div>

                        <!-- /.card-header -->
                        <div class="card-body">
                            <div class="cuslist-tbl row">
                                <div class="col md-2">
                                    <div class="form-group mb-1">
                                        <label for="exampleInputEmail1">Date</label>
                                        <input type="email" class="form-control" id="exampleInputEmail1" placeholder="Select Date">
                                    </div>
                                </div>
                                <div class="col-md-2">
                                    <div class="form-group mb-1">
                                        <label for="exampleInputEmail1">Member</label>
                                        <input type="email" class="form-control" id="exampleInputEmail1" placeholder="Enter Code">
                                    </div>
                                </div>                                
                                <div class="col-md-2 mb-1">
                                    <div class="form-group mb-1">
                                        <label for="exampleInputEmail1">Date</label>
                                        <input type="email" class="form-control" id="exampleInputEmail1" placeholder="Enter Code">
                                    </div>
                                </div>
                                <div class="col-md-2 mb-1">
                                    <div class="form-group mb-1">
                                        <label for="exampleInputEmail1">Date</label>
                                        <input type="email" class="form-control" id="exampleInputEmail1" placeholder="Enter Code">
                                    </div>
                                </div>
                                <div class="col-md-2 mb-1">
                                    <div class="form-group mb-1">
                                        <label for="exampleInputEmail1">Date</label>
                                        <input type="email" class="form-control" id="exampleInputEmail1" placeholder="Enter Code">
                                    </div>
                                </div>
                                <div class="col-md-2 row lastbtn">
                                    <div class="form-group col-md-6 mb-1">
                                        <button type="button" class="btn btn-block btn-primary btn-xs">Search</button>
                                    </div>
                                    <div class="form-group col-md-6 mb-1">
                                        <button type="button" class="btn btn-block btn-danger btn-xs">Clear</button>
                                    </div>
                                </div>
                            </div>
                            <table id="example2" class="table table-bordered table-hover">
                                <thead>
                                    <tr>
                                        <th>Sr.No</th>
                                        <th>Name</th>
                                        <th>DOB</th>
                                        <th>PhoneNo</th>                                       
                                        <th>Email</th>
                                        <th>Address</th>
                                        <th>Agency Name</th>
                                        <th>Client Name</th>                                        
                                        <th>CreatedBy</th>                                        
                                        <th>MemberType</th>
                                        <th>Action</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>1</td>
                                        <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>                                       
                                        <td><span class="label label-success">Member</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info" data-toggle="tooltip" title="Edit"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning" data-toggle="tooltip" title="Deactive"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger" data-toggle="tooltip" title="Remove"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>2</td>
                                         <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>  
                                        <td><span class="label label-success">Member</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>3</td>
                                        <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>  
                                        <td><span class="label label-success">Member</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>4</td>
                                         <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>  
                                        <td><span class="label label-success">Member</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>5</td>
                                         <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>  
                                        <td><span class="label label-warning">NonMember</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>6</td>
                                        <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>  
                                        <td><span class="label label-success">Active</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>7</td>
                                         <td>Sumit Panchal</td>
                                        <td>24-June-1995</td>
                                        <td>9428646835</td>                                        
                                        <td>sumit@gmail.com</td>                                        
                                        <td>Ahemdabad</td>                                      
                                        <td>Airmad</td> 
                                        <td>Milind Solanki</td>                                      
                                        <td>App-23.12.20 03:17 AM</td>  
                                        <td><span class="label label-warning">NonMember</span></td>
                                        <td>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-info"><i class="fas fa-edit"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-warning"><i class="fas fa-thumbs-down"></i></a>
                                            </div>
                                            <div class="btn-group btn-group-sm">
                                                <a href="#" class="btn btn-danger"><i class="fas fa-trash"></i></a>
                                            </div>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <!-- /.card-body -->
                    </div>
                    <!-- /.card -->
                    <!-- /.card -->
                </div>
                <!-- /.col -->
            </div>
            <!-- /.row -->
        </section>
        <!-- /.content-wrapper -->
</asp:Content>

