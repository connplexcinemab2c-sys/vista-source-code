<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/MasterPage.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="Admin_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1 class="m-0 text-dark"><small>Dashboard</small></h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Dashboard</a></li>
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
            <div class="container-fluid">
                <!-- Small boxes (Stat box) -->
                <div class="row">
                    <div class="col-12 col-sm-6 col-md-2">
                        <div class="info-box">
                            <span class="info-box-icon bg-success elevation-1"><i class="fas fa-users"></i></span>

                            <div class="info-box-content">
                                <span class="info-box-text">Logged In</span>
                                <span class="info-box-number">10
                                </span>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-12 col-sm-6 col-md-2">
                        <div class="info-box mb-3">
                            <span class="info-box-icon bg-danger elevation-1"><i class="fas fa-users"></i></span>

                            <div class="info-box-content">
                                <span class="info-box-text">Not LoggedIn</span>
                                <span class="info-box-number">5</span>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->

                    <!-- fix for small devices only -->
                    <div class="clearfix hidden-md-up"></div>

                    <div class="col-12 col-sm-6 col-md-2">
                        <div class="info-box mb-3">
                            <span class="info-box-icon bg-info elevation-1"><i class="fas fa-user-shield"></i></span>

                            <div class="info-box-content">
                                <span class="info-box-text">Total Member</span>
                                <span class="info-box-number">20</span>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                    <div class="col-12 col-sm-6 col-md-2">
                        <div class="info-box mb-3">
                            <span class="info-box-icon bg-warning elevation-1"><i class="fas fa-user"></i></span>

                            <div class="info-box-content">
                                <span class="info-box-text">Revanue</span>
                                <span class="info-box-number">5000</span>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <div class="col-12 col-sm-6 col-md-2">
                        <div class="info-box mb-3">
                            <span class="info-box-icon bg-info elevation-1"><i class="fas fa-clock"></i></span>

                            <div class="info-box-content">
                                <span class="info-box-text">New Member</span>
                                <span class="info-box-number">10</span>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <div class="col-12 col-sm-6 col-md-2">
                        <div class="info-box mb-3">
                            <span class="info-box-icon bg-warning elevation-1"><i class="fas fa-ticket-alt"></i></span>

                            <div class="info-box-content">
                                <span class="info-box-text">Total Complain</span>
                                <span class="info-box-number">20</span>
                            </div>
                            <!-- /.info-box-content -->
                        </div>
                        <!-- /.info-box -->
                    </div>
                    <!-- /.col -->
                </div>
                <!-- /.row -->
                <!-- Main row -->
                <%--<div class="row">
                    <!-- Left col -->
                    <section class="col-lg-9 connectedSortable">
                        <div class="card">
                            <div class="row card-header m-0">
                                <div class="col-sm-6">

                                    <h3 class="card-title"><i class="fas fa-user-shield"></i>Current Duties</h3>

                                </div>
                                <div class="col-sm-6">
                                    <ul class="nav current-duties" id="custom-tabs-four-tab" role="tablist" style="justify-content: flex-end;">
                                        <li class="nav-item">
                                            <a class="nav-link active" id="custom-tabs-four-home-tab" data-toggle="pill" href="#custom-tabs-four-home" role="tab" aria-controls="custom-tabs-four-home" aria-selected="true">Guard</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" id="custom-tabs-four-profile-tab" data-toggle="pill" href="#custom-tabs-four-profile" role="tab" aria-controls="custom-tabs-four-profile" aria-selected="false">Parking</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" id="custom-tabs-four-messages-tab" data-toggle="pill" href="#custom-tabs-four-messages" role="tab" aria-controls="custom-tabs-four-messages" aria-selected="false">Tickets</a>
                                        </li>
                                        <li class="nav-item">
                                            <a class="nav-link" id="custom-tabs-four-settings-tab" data-toggle="pill" href="#custom-tabs-four-settings" role="tab" aria-controls="custom-tabs-four-settings" aria-selected="false">Incidents</a>
                                        </li>
                                    </ul>
                                </div>
                            </div>

                            <div class="tab-content" id="custom-tabs-four-tabContent">
                                <div class="tab-pane fade show active" id="custom-tabs-four-home" role="tabpanel" aria-labelledby="custom-tabs-four-home-tab">
                                    <table class="table table-head-fixed text-nowrap curentduty-tbl">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Guard</th>
                                                <th>Site</th>
                                                <th>Duty Time</th>
                                                <th>Duty Hours</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>1</td>
                                                <td>E1017-Sumit Panchal</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>2</td>
                                                <td>E1018-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>3</td>
                                                <td>E1019-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>4</td>
                                                <td>E1022-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>5</td>
                                                <td>E1025-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>6</td>
                                                <td>E1026-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>7</td>
                                                <td>E1027-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>8</td>
                                                <td>E1017-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="tab-pane fade" id="custom-tabs-four-profile" role="tabpanel" aria-labelledby="custom-tabs-four-profile-tab">
                                    <table class="table table-head-fixed text-nowrap curentduty-tbl">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Guard</th>
                                                <th>Site</th>
                                                <th>Duty Time</th>
                                                <th>Duty Hours</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>1</td>
                                                <td>E1017-Sumit Panchal</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>2</td>
                                                <td>E1018-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>3</td>
                                                <td>E1019-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>4</td>
                                                <td>E1022-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>5</td>
                                                <td>E1025-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>6</td>
                                                <td>E1026-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>7</td>
                                                <td>E1027-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>8</td>
                                                <td>E1017-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="tab-pane fade" id="custom-tabs-four-messages" role="tabpanel" aria-labelledby="custom-tabs-four-messages-tab">
                                    <table class="table table-head-fixed text-nowrap curentduty-tbl">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Guard</th>
                                                <th>Site</th>
                                                <th>Duty Time</th>
                                                <th>Duty Hours</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>1</td>
                                                <td>E1017-Sumit Panchal</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>2</td>
                                                <td>E1018-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>3</td>
                                                <td>E1019-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>4</td>
                                                <td>E1022-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>5</td>
                                                <td>E1025-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>6</td>
                                                <td>E1026-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>7</td>
                                                <td>E1027-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>8</td>
                                                <td>E1017-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="tab-pane fade" id="custom-tabs-four-settings" role="tabpanel" aria-labelledby="custom-tabs-four-settings-tab">
                                    <table class="table table-head-fixed text-nowrap curentduty-tbl">
                                        <thead>
                                            <tr>
                                                <th>#</th>
                                                <th>Guard</th>
                                                <th>Site</th>
                                                <th>Duty Time</th>
                                                <th>Duty Hours</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            <tr>
                                                <td>1</td>
                                                <td>E1017-Sumit Panchal</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>2</td>
                                                <td>E1018-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>3</td>
                                                <td>E1019-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>4</td>
                                                <td>E1022-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>5</td>
                                                <td>E1025-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>6</td>
                                                <td>E1026-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>7</td>
                                                <td>E1027-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                            <tr>
                                                <td>8</td>
                                                <td>E1017-Himanshu Badhwar</td>
                                                <td>345 Dufferin St Toronto, Ontario</td>
                                                <td>27th 22:00 to 28th 06:00</td>
                                                <td>8.00</td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                            </div>
                            <!-- /.card -->
                        </div>
                        <!-- Custom tabs (Charts with tabs)-->

                    </section>
                    <!-- /.Left col -->
                    <!-- right col (We are only adding the ID to make the widgets sortable)-->
                    <section class="col-lg-3 connectedSortable">

                        <div class="card">
                            <div class="card-header">
                                <h3 class="card-title"><i class="fas fa-user-shield"></i>Duty Count Summary</h3>
                                <div class="card-tools">
                                    <button type="button" class="btn btn-tool" data-card-widget="collapse">
                                        <i class="fas fa-minus"></i>
                                    </button>
                                    <button type="button" class="btn btn-tool" data-card-widget="remove">
                                        <i class="fas fa-times"></i>
                                    </button>
                                </div>
                            </div>
                            <!-- /.card-header -->
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-8">
                                        <div class="chart-responsive">
                                            <canvas id="pieChart" height="200"></canvas>
                                        </div>
                                        <!-- ./chart-responsive -->
                                    </div>
                                    <!-- /.col -->
                                </div>
                                <!-- /.row -->
                            </div>
                            <!-- /.card-body -->
                            <div class="card-footer bg-white p-0">
                                <ul class="nav nav-pills flex-column">
                                    <li class="nav-item">
                                        <a href="#" class="nav-link">Logged In
                      <span class="float-right text-success">
                          <i class="fas fa-fingerprint"></i>4
                      </span>
                                        </a>
                                    </li>
                                    <li class="nav-item">
                                        <a href="#" class="nav-link">Not logged In
                      <span class="float-right text-danger">
                          <i class="fas fa-fingerprint"></i>1
                      </span>
                                        </a>
                                    </li>
                                </ul>
                            </div>
                            <!-- /.footer -->
                        </div>
                        <!-- /.card -->


                    </section>
                    <!-- right col -->
                </div>--%>
                <!-- /.row (main row) -->
            </div>
            <!-- /.container-fluid -->
        </section>
        <!-- /.content -->
    </div>
    <!-- /.content-wrapper -->

    <!-- Control Sidebar -->
    <aside class="control-sidebar control-sidebar-dark">
        <!-- Control sidebar content goes here -->
        <div class="p-3">
            <h5>Title</h5>
            <p>Sidebar content</p>
        </div>
    </aside>
    <!-- /.control-sidebar -->

</asp:Content>

