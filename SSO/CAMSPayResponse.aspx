<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CAMSPayResponse.aspx.cs" Inherits="CAMSPayResponse" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
  
       <link rel="preconnect" href="https://fonts.gstatic.com">
        <link href="https://fonts.googleapis.com/css2?family=Oxygen&display=swap" rel="stylesheet">
        <script type="text/javascript">
              function printNew() {
                let printContents, popupWin;
                printContents = document.getElementById('txnTable').innerHTML;
                popupWin = window.open('', '_blank', 'top=0,left=0,height=100%,width=auto');
                popupWin.document.open();

                popupWin.document.write(`
                <html>
                    <head> 
                    <title>Transaction Detail</title>
                    <style type='text/css'>
                    

                        @media print {
                            .noPrint{
                                display:none;
                            }
                        }

                        table{
                            width:100%; 
                            border-collapse: collapse;
                            font-size: 12px !important
                            border: 1px solid #888;
                        }
                        td, th {
                            border: 1px solid #888;
                            padding: 8px;
                        }
                    </style>
                    </head>
                <body onload="window.print();window.close()">${printContents}</body>
                </html>`
                );
                popupWin.document.close();
            }
        </script>
        <style>
           html, body{
                height: 100%;
                font-family: 'Oxygen', sans-serif;
                overflow: hidden;
            }

            table {
                border-collapse: collapse;
            }

            table, th, td {
                border: none;
            }

            table td, table th {
                padding: 5px;
                width: 50%;
                font-size: 15px;
            }

            .line {
                height: 1px;
                background: #e1e1e1;
                width: 100%;
                margin: auto;
                margin-top: 10px;
                margin-bottom: 10px;
            }

           
            .message-container{
                height: 100%;
                display: flex;
                align-items: center;
                justify-content: center;
                flex-direction: column;
            }

            .msg-card{
                width: 350px;
                border-radius: 4px;
                padding: 30px 30px;
                box-shadow: rgb(99 99 99 / 20%) 0px 2px 8px 0px;
            }

            .msg-body .heading {
                text-align: center;
                font-size: 30px;
                margin-bottom: 30px;
            }

            .msg-body .c-row {
                padding: 8px;
                font-size: 14px;
                display: flex;
            }

            .msg-footer {
                margin-top: 20px;
                padding: 10px 0;
                display: flex;
                justify-content: flex-end;
            }

            .btn {
                border: 0;
                background: #000;
                color: #fff;
                transition: 0.2s all;
                border-radius: 2px;
                margin-bottom: 0;
                padding: 10px 30px;
                font-size: 12px;
                text-transform: uppercase;
                margin-right: 10px;
                cursor: pointer;
                border-radius: 4px;
            }
            .d-none {
                display: none;
            }

            .text-uppercase {
                text-transform: uppercase;
            }

          /*[start]  rotation*/


          .rotateDevice {

  position: fixed;

  z-index: 1000;

  top: 0;

  left: 0;

  height: 100%;

  width: 100%;

  background: rgb(255, 255, 255) url(rotate.gif) 50% 50%

    no-repeat;

  background-size: 60%;

  display: none;

}

@media (orientation: portrait) {

  .rotateDevice {

    display: block;

  }

}

@media (orientation: landscape) {

  .rotateDevice {

    display: none;

  }

}

#form1{
overflow-y: scroll;
height: 100%;
}

          /*[end] rotation*/


        </style>
        </head>
<body>
    <form id="form1" runat="server" method ="post" action="CAMSPayResponse.aspx">
        <div>
            <asp:Label ID="lblGetstatus" runat="server" Visible="false"></asp:Label>
             <!-- success block -->


    <div class="message-container" id="divsuccess" runat="server" visible="false">
        <div class="msg-card">
            <div class="msg-header"></div>
            <asp:Panel ID="pnl1" runat="server">  
            <table class="msg-body" id="txnTable">
                <tr><td colspan="2" class="noPrint">
                    <div class="heading">
                        <img src="success.svg">
                        <div>Payment Successful</div>
                    </div>
                    <div class="line"></div>
                </td>
                </tr>
                <tr>
                    <td>Payment Type</td>
                    <td class="text-uppercase"><asp:Label id="lblpmttype" runat="server" Text=""/></td>
                </tr>

               <%-- <tr>
                    <td>Bank</td>
                    <td class="text-uppercase"><asp:Label id="lblbankname" runat="server" Text=""/></td>
                </tr>--%>

                <tr>
                    <td>Amount Paid</td>
                    <td class="text-uppercase"><asp:Label id="lblAmount" runat="server" Text="0"></asp:Label></td>
                </tr>

                <tr>
                    <td>Transaction id</td>
                    <td class="text-uppercase"><asp:Label id="lbltransaction" runat="server" Text=""/></td>
                </tr>

                <tr class="d-none">
                    <td>Payment Status</td>
                    <td class="text-uppercase">Successful</td>
                </tr>
            </table>
         
            <div class="line"></div>
                  </asp:Panel>
            <div class="msg-footer noPrint">
               
                <button type="button" class="btn" onclick="printNew()">Print</button>
                <button class="btn" onclick="window.close();">Close</button>
            </div>
        </div>
    </div>
  

    <!-- Failed Payment Block-->

    <div class="message-container" id="divfailed" runat="server" visible="false">
        <div class="msg-card">
            <div class="msg-header"></div>
            <div class="msg-body">
                <div class="heading">
                    <img src="fail.svg">
                    <div>Payment Failed</div>
                </div>
               <div class="line"></div>
                <p style="text-align: center;">Your bank hasn't confirmed this payment. </p>
                <div class="line"></div>
                <div>&nbsp;</div>
            </div>
            <div class="msg-footer">
                <button class="btn" onclick="window.close();">Close</button>
            </div>
        </div>
    </div>
        </div>
        <%-- <asp:Button ID="btnPrint" class="btn" runat="server" Text="Print" OnClick="btnPrint_Click" />--%>
    </form>

    <div class="rotateDevice"></div>  <%--/*[end] rotation*/--%>


</body>
</html>
