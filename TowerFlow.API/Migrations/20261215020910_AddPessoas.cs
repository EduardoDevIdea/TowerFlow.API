using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TowerFlow.API.Migrations
{
    /// <inheritdoc />
    public partial class AddPessoas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pessoas",
                columns: table => new
                {
                    IdPessoa = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    IdCondominio = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Sobrenome = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CpfCnpj = table.Column<string>(type: "varchar(18)", maxLength: 18, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Telefone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Morador = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Sindico = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Proprietario = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pessoas", x => x.IdPessoa);
                    table.ForeignKey(
                        name: "FK_Pessoas_Condominios_IdCondominio",
                        column: x => x.IdCondominio,
                        principalTable: "Condominios",
                        principalColumn: "IdCondominio",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Pessoas",
                columns: new[] { "IdPessoa", "CpfCnpj", "Email", "IdCondominio", "Morador", "Nome", "Proprietario", "Sindico", "Sobrenome", "Telefone" },
                values: new object[,]
                {
                    { 1, "002.212.569-24", "gabriela.santos.X2@email.com", 1, true, "Gabriela", false, false, "Santos", "(11) 93363-7518" },
                    { 2, "003.784.310-32", "felipe.santos.X3@email.com", 1, true, "Felipe", false, false, "Santos", "(11) 95549-3881" },
                    { 3, "004.565.131-82", "daniel.oliveira.X4@email.com", 1, true, "Daniel", false, false, "Oliveira", "(11) 96194-4576" },
                    { 4, "005.733.833-58", "bruno.silva.X5@email.com", 1, true, "Bruno", false, false, "Silva", "(11) 91397-7399" },
                    { 5, "006.722.564-26", "bruno.almeida.X6@email.com", 1, true, "Bruno", false, false, "Almeida", "(11) 91373-3773" },
                    { 6, "007.103.581-81", "felipe.rodrigues.X7@email.com", 1, true, "Felipe", false, false, "Rodrigues", "(11) 97734-4460" },
                    { 7, "008.145.802-65", "bruno.silva.X8@email.com", 1, true, "Bruno", false, false, "Silva", "(11) 92036-3249" },
                    { 8, "009.682.229-13", "henrique.oliveira.X9@email.com", 1, true, "Henrique", false, false, "Oliveira", "(11) 96440-5642" },
                    { 9, "010.735.664-29", "ana.lima.X10@email.com", 1, true, "Ana", false, false, "Lima", "(11) 91119-4286" },
                    { 10, "011.745.163-51", "carla.silva.X11@email.com", 1, true, "Carla", false, false, "Silva", "(11) 91108-8179" },
                    { 11, "012.549.108-83", "eduarda.pereira.X12@email.com", 1, true, "Eduarda", false, false, "Pereira", "(11) 91116-1027" },
                    { 12, "013.131.921-92", "ana.costa.X13@email.com", 1, true, "Ana", false, false, "Costa", "(11) 95150-4377" },
                    { 13, "014.435.227-48", "gabriela.silva.X14@email.com", 1, true, "Gabriela", false, false, "Silva", "(11) 98129-5790" },
                    { 14, "015.915.627-75", "eduarda.oliveira.X15@email.com", 1, true, "Eduarda", false, false, "Oliveira", "(11) 91174-8934" },
                    { 15, "016.738.245-19", "joão.souza.X16@email.com", 1, true, "João", false, false, "Souza", "(11) 95068-3998" },
                    { 16, "017.221.293-62", "henrique.santos.X17@email.com", 1, true, "Henrique", false, false, "Santos", "(11) 95615-9882" },
                    { 17, "018.742.360-59", "henrique.costa.X18@email.com", 1, true, "Henrique", false, false, "Costa", "(11) 99907-6856" },
                    { 18, "019.935.124-29", "ana.souza.X19@email.com", 1, true, "Ana", false, false, "Souza", "(11) 93388-1346" },
                    { 19, "020.479.184-98", "carla.pereira.X20@email.com", 1, true, "Carla", false, false, "Pereira", "(11) 92092-1954" },
                    { 20, "021.775.842-10", "daniel.souza.X21@email.com", 1, true, "Daniel", false, false, "Souza", "(11) 91378-8563" },
                    { 21, "022.932.859-34", "isabela.oliveira.X22@email.com", 1, false, "Isabela", true, false, "Oliveira", "(11) 95907-6709" },
                    { 22, "023.367.264-12", "gabriela.santos.X23@email.com", 1, false, "Gabriela", true, false, "Santos", "(11) 93077-9400" },
                    { 23, "024.221.894-26", "joão.ferreira.X24@email.com", 1, false, "João", true, false, "Ferreira", "(11) 93652-6039" },
                    { 24, "025.209.637-44", "felipe.ferreira.X25@email.com", 1, false, "Felipe", true, false, "Ferreira", "(11) 98927-5003" },
                    { 25, "026.516.588-94", "daniel.almeida.X26@email.com", 1, false, "Daniel", true, false, "Almeida", "(11) 98292-2154" },
                    { 26, "027.263.945-74", "bruno.silva.X27@email.com", 1, false, "Bruno", true, false, "Silva", "(11) 94635-6316" },
                    { 27, "028.918.966-89", "eduarda.santos.X28@email.com", 1, false, "Eduarda", true, false, "Santos", "(11) 92553-4004" },
                    { 28, "029.947.839-76", "felipe.costa.X29@email.com", 1, false, "Felipe", true, false, "Costa", "(11) 93524-4056" },
                    { 29, "030.322.898-69", "felipe.rodrigues.X30@email.com", 1, false, "Felipe", true, false, "Rodrigues", "(11) 92705-3493" },
                    { 30, "031.675.173-47", "carla.rodrigues.X31@email.com", 1, false, "Carla", true, false, "Rodrigues", "(11) 98245-8919" },
                    { 31, "032.947.519-89", "henrique.almeida.X32@email.com", 1, false, "Henrique", true, false, "Almeida", "(11) 99721-2405" },
                    { 32, "033.670.550-73", "felipe.oliveira.X33@email.com", 1, false, "Felipe", true, false, "Oliveira", "(11) 91999-8253" },
                    { 33, "034.747.280-57", "daniel.pereira.X34@email.com", 1, false, "Daniel", true, false, "Pereira", "(11) 98096-6235" },
                    { 34, "035.147.150-29", "bruno.almeida.X35@email.com", 1, false, "Bruno", true, false, "Almeida", "(11) 93822-2543" },
                    { 35, "036.892.522-42", "carla.oliveira.X36@email.com", 1, false, "Carla", true, false, "Oliveira", "(11) 95083-7869" },
                    { 36, "037.419.870-37", "gabriela.almeida.X37@email.com", 1, false, "Gabriela", false, true, "Almeida", "(11) 92651-9441" },
                    { 37, "038.448.959-16", "felipe.costa.X38@email.com", 1, false, "Felipe", false, true, "Costa", "(11) 95239-8924" },
                    { 38, "039.892.900-11", "daniel.almeida.X39@email.com", 1, false, "Daniel", false, true, "Almeida", "(11) 93684-6221" },
                    { 39, "040.469.708-68", "ana.rodrigues.X40@email.com", 1, false, "Ana", false, true, "Rodrigues", "(11) 99860-3665" },
                    { 40, "041.127.406-68", "joão.ferreira.X41@email.com", 1, false, "João", false, true, "Ferreira", "(11) 91383-7167" },
                    { 41, "042.409.296-63", "felipe.souza.X42@email.com", 1, false, "Felipe", false, true, "Souza", "(11) 96792-6448" },
                    { 42, "043.189.222-84", "daniel.costa.X43@email.com", 1, false, "Daniel", false, true, "Costa", "(11) 93617-9809" },
                    { 43, "044.620.415-23", "daniel.silva.X44@email.com", 1, false, "Daniel", false, true, "Silva", "(11) 92648-6794" },
                    { 44, "045.262.689-27", "bruno.almeida.X45@email.com", 1, false, "Bruno", false, true, "Almeida", "(11) 96776-6871" },
                    { 45, "046.653.478-48", "isabela.souza.X46@email.com", 1, false, "Isabela", false, true, "Souza", "(11) 92757-8113" },
                    { 46, "047.704.469-68", "felipe.pereira.X47@email.com", 1, true, "Felipe", true, false, "Pereira", "(11) 99771-7269" },
                    { 47, "048.585.830-71", "carla.souza.X48@email.com", 1, true, "Carla", true, false, "Souza", "(11) 93855-6302" },
                    { 48, "049.989.551-86", "henrique.lima.X49@email.com", 1, true, "Henrique", true, false, "Lima", "(11) 91372-4719" },
                    { 49, "050.605.465-10", "eduarda.santos.X50@email.com", 1, true, "Eduarda", true, false, "Santos", "(11) 99576-5151" },
                    { 50, "051.742.472-18", "daniel.lima.X51@email.com", 1, true, "Daniel", true, false, "Lima", "(11) 92695-8171" },
                    { 51, "052.944.550-28", "eduarda.almeida.X52@email.com", 1, true, "Eduarda", true, false, "Almeida", "(11) 99524-8945" },
                    { 52, "053.857.554-38", "gabriela.costa.X53@email.com", 1, true, "Gabriela", true, false, "Costa", "(11) 91568-1981" },
                    { 53, "054.926.611-23", "joão.costa.X54@email.com", 1, true, "João", true, false, "Costa", "(11) 94394-2207" },
                    { 54, "055.104.686-11", "daniel.santos.X55@email.com", 1, true, "Daniel", true, false, "Santos", "(11) 93118-9248" },
                    { 55, "056.458.637-21", "isabela.rodrigues.X56@email.com", 1, true, "Isabela", true, false, "Rodrigues", "(11) 98130-3595" },
                    { 56, "057.100.685-18", "felipe.silva.X57@email.com", 1, true, "Felipe", true, false, "Silva", "(11) 95772-8079" },
                    { 57, "058.910.708-89", "felipe.ferreira.X58@email.com", 1, true, "Felipe", true, false, "Ferreira", "(11) 94169-4637" },
                    { 58, "059.859.946-82", "isabela.ferreira.X59@email.com", 1, true, "Isabela", true, false, "Ferreira", "(11) 96963-1802" },
                    { 59, "060.862.267-73", "henrique.almeida.X60@email.com", 1, true, "Henrique", true, false, "Almeida", "(11) 99695-8255" },
                    { 60, "061.915.275-34", "isabela.lima.X61@email.com", 1, true, "Isabela", true, false, "Lima", "(11) 98384-4242" },
                    { 61, "062.925.153-85", "felipe.almeida.X62@email.com", 1, true, "Felipe", false, true, "Almeida", "(11) 94127-8649" },
                    { 62, "063.977.218-88", "daniel.santos.X63@email.com", 1, true, "Daniel", false, true, "Santos", "(11) 95610-9714" },
                    { 63, "064.690.385-21", "ana.pereira.X64@email.com", 1, true, "Ana", false, true, "Pereira", "(11) 92792-7718" },
                    { 64, "065.517.443-60", "bruno.santos.X65@email.com", 1, true, "Bruno", false, true, "Santos", "(11) 99822-7387" },
                    { 65, "066.532.656-57", "carla.almeida.X66@email.com", 1, true, "Carla", false, true, "Almeida", "(11) 91394-3550" },
                    { 66, "067.892.967-38", "isabela.almeida.X67@email.com", 1, true, "Isabela", false, true, "Almeida", "(11) 93152-4673" },
                    { 67, "068.149.844-50", "isabela.rodrigues.X68@email.com", 1, true, "Isabela", false, true, "Rodrigues", "(11) 98540-8049" },
                    { 68, "069.889.226-65", "isabela.oliveira.X69@email.com", 1, true, "Isabela", false, true, "Oliveira", "(11) 96523-5136" },
                    { 69, "070.709.354-42", "henrique.lima.X70@email.com", 1, true, "Henrique", false, true, "Lima", "(11) 92262-2021" },
                    { 70, "071.561.416-51", "bruno.lima.X71@email.com", 1, true, "Bruno", false, true, "Lima", "(11) 97164-2385" },
                    { 71, "072.417.832-95", "gabriela.ferreira.X72@email.com", 1, false, "Gabriela", true, true, "Ferreira", "(11) 94045-3563" },
                    { 72, "073.597.199-22", "carla.lima.X73@email.com", 1, false, "Carla", true, true, "Lima", "(11) 99336-4475" },
                    { 73, "074.529.918-48", "henrique.costa.X74@email.com", 1, false, "Henrique", true, true, "Costa", "(11) 98412-2002" },
                    { 74, "075.712.952-18", "eduarda.oliveira.X75@email.com", 1, false, "Eduarda", true, true, "Oliveira", "(11) 93651-7491" },
                    { 75, "076.528.985-23", "daniel.pereira.X76@email.com", 1, false, "Daniel", true, true, "Pereira", "(11) 96664-3363" },
                    { 76, "077.393.694-34", "eduarda.pereira.X77@email.com", 1, true, "Eduarda", true, true, "Pereira", "(11) 92573-5358" },
                    { 77, "078.255.301-29", "ana.santos.X78@email.com", 1, true, "Ana", true, true, "Santos", "(11) 97544-4284" },
                    { 78, "079.496.134-86", "isabela.silva.X79@email.com", 1, true, "Isabela", true, true, "Silva", "(11) 91382-2387" },
                    { 79, "080.878.874-13", "felipe.costa.X80@email.com", 1, true, "Felipe", true, true, "Costa", "(11) 96071-9125" },
                    { 80, "081.212.989-36", "isabela.silva.X81@email.com", 1, true, "Isabela", true, true, "Silva", "(11) 92112-3423" },
                    { 81, "082.323.239-67", "ana.santos.Y82@email.com", 2, true, "Ana", false, false, "Santos", "(11) 96643-4858" },
                    { 82, "083.750.895-60", "ana.pereira.Y83@email.com", 2, true, "Ana", false, false, "Pereira", "(11) 94206-5384" },
                    { 83, "084.951.362-62", "felipe.silva.Y84@email.com", 2, true, "Felipe", false, false, "Silva", "(11) 91975-9135" },
                    { 84, "085.819.308-64", "isabela.lima.Y85@email.com", 2, true, "Isabela", false, false, "Lima", "(11) 96232-2589" },
                    { 85, "086.311.924-63", "ana.silva.Y86@email.com", 2, true, "Ana", false, false, "Silva", "(11) 91860-8309" },
                    { 86, "087.894.290-46", "isabela.santos.Y87@email.com", 2, true, "Isabela", false, false, "Santos", "(11) 97528-5416" },
                    { 87, "088.977.528-28", "bruno.santos.Y88@email.com", 2, true, "Bruno", false, false, "Santos", "(11) 94740-4248" },
                    { 88, "089.727.738-11", "ana.santos.Y89@email.com", 2, true, "Ana", false, false, "Santos", "(11) 94286-3026" },
                    { 89, "090.930.133-14", "gabriela.lima.Y90@email.com", 2, true, "Gabriela", false, false, "Lima", "(11) 93268-1296" },
                    { 90, "091.970.966-33", "eduarda.lima.Y91@email.com", 2, true, "Eduarda", false, false, "Lima", "(11) 97073-6599" },
                    { 91, "092.171.254-44", "isabela.silva.Y92@email.com", 2, true, "Isabela", false, false, "Silva", "(11) 94719-7217" },
                    { 92, "093.778.463-24", "daniel.rodrigues.Y93@email.com", 2, true, "Daniel", false, false, "Rodrigues", "(11) 98339-1058" },
                    { 93, "094.286.629-75", "isabela.pereira.Y94@email.com", 2, true, "Isabela", false, false, "Pereira", "(11) 96283-2744" },
                    { 94, "095.257.432-52", "henrique.almeida.Y95@email.com", 2, true, "Henrique", false, false, "Almeida", "(11) 95119-7310" },
                    { 95, "096.561.950-75", "gabriela.silva.Y96@email.com", 2, true, "Gabriela", false, false, "Silva", "(11) 97647-2777" },
                    { 96, "097.583.668-94", "bruno.costa.Y97@email.com", 2, true, "Bruno", false, false, "Costa", "(11) 95808-4356" },
                    { 97, "098.669.890-48", "gabriela.santos.Y98@email.com", 2, true, "Gabriela", false, false, "Santos", "(11) 91238-6317" },
                    { 98, "099.437.576-17", "joão.ferreira.Y99@email.com", 2, true, "João", false, false, "Ferreira", "(11) 94855-1895" },
                    { 99, "100.820.917-95", "bruno.almeida.Y100@email.com", 2, true, "Bruno", false, false, "Almeida", "(11) 99905-6966" },
                    { 100, "101.511.482-16", "isabela.oliveira.Y101@email.com", 2, true, "Isabela", false, false, "Oliveira", "(11) 98279-7805" },
                    { 101, "102.959.799-14", "joão.costa.Y102@email.com", 2, false, "João", true, false, "Costa", "(11) 98386-2071" },
                    { 102, "103.540.133-48", "henrique.pereira.Y103@email.com", 2, false, "Henrique", true, false, "Pereira", "(11) 91992-7326" },
                    { 103, "104.474.686-37", "carla.santos.Y104@email.com", 2, false, "Carla", true, false, "Santos", "(11) 91881-1096" },
                    { 104, "105.749.995-58", "henrique.ferreira.Y105@email.com", 2, false, "Henrique", true, false, "Ferreira", "(11) 97388-8279" },
                    { 105, "106.508.423-29", "joão.santos.Y106@email.com", 2, false, "João", true, false, "Santos", "(11) 98511-1299" },
                    { 106, "107.775.131-64", "ana.lima.Y107@email.com", 2, false, "Ana", true, false, "Lima", "(11) 99823-3802" },
                    { 107, "108.884.571-88", "daniel.souza.Y108@email.com", 2, false, "Daniel", true, false, "Souza", "(11) 99639-6114" },
                    { 108, "109.794.789-73", "bruno.silva.Y109@email.com", 2, false, "Bruno", true, false, "Silva", "(11) 97708-2832" },
                    { 109, "110.803.556-19", "joão.oliveira.Y110@email.com", 2, false, "João", true, false, "Oliveira", "(11) 93790-8791" },
                    { 110, "111.708.292-34", "daniel.silva.Y111@email.com", 2, false, "Daniel", true, false, "Silva", "(11) 97027-2398" },
                    { 111, "112.655.731-20", "henrique.costa.Y112@email.com", 2, false, "Henrique", true, false, "Costa", "(11) 97293-4162" },
                    { 112, "113.524.698-76", "eduarda.rodrigues.Y113@email.com", 2, false, "Eduarda", true, false, "Rodrigues", "(11) 93164-8392" },
                    { 113, "114.633.555-17", "bruno.costa.Y114@email.com", 2, false, "Bruno", true, false, "Costa", "(11) 98465-2435" },
                    { 114, "115.573.546-69", "bruno.almeida.Y115@email.com", 2, false, "Bruno", true, false, "Almeida", "(11) 95009-9978" },
                    { 115, "116.379.642-35", "carla.santos.Y116@email.com", 2, false, "Carla", true, false, "Santos", "(11) 94716-4470" },
                    { 116, "117.157.633-14", "daniel.santos.Y117@email.com", 2, false, "Daniel", false, true, "Santos", "(11) 98669-5571" },
                    { 117, "118.857.424-16", "daniel.souza.Y118@email.com", 2, false, "Daniel", false, true, "Souza", "(11) 91399-3075" },
                    { 118, "119.735.267-84", "daniel.silva.Y119@email.com", 2, false, "Daniel", false, true, "Silva", "(11) 99962-5805" },
                    { 119, "120.284.501-32", "gabriela.silva.Y120@email.com", 2, false, "Gabriela", false, true, "Silva", "(11) 94183-2328" },
                    { 120, "121.155.513-83", "gabriela.santos.Y121@email.com", 2, false, "Gabriela", false, true, "Santos", "(11) 94921-7820" },
                    { 121, "122.920.138-96", "felipe.pereira.Y122@email.com", 2, false, "Felipe", false, true, "Pereira", "(11) 96862-8204" },
                    { 122, "123.222.640-45", "gabriela.costa.Y123@email.com", 2, false, "Gabriela", false, true, "Costa", "(11) 97903-9314" },
                    { 123, "124.475.504-47", "bruno.costa.Y124@email.com", 2, false, "Bruno", false, true, "Costa", "(11) 98664-7134" },
                    { 124, "125.231.812-54", "ana.rodrigues.Y125@email.com", 2, false, "Ana", false, true, "Rodrigues", "(11) 94242-7571" },
                    { 125, "126.910.317-64", "bruno.ferreira.Y126@email.com", 2, false, "Bruno", false, true, "Ferreira", "(11) 95253-8424" },
                    { 126, "127.228.875-40", "felipe.ferreira.Y127@email.com", 2, true, "Felipe", true, false, "Ferreira", "(11) 97600-1322" },
                    { 127, "128.860.866-62", "eduarda.silva.Y128@email.com", 2, true, "Eduarda", true, false, "Silva", "(11) 93013-5882" },
                    { 128, "129.108.469-61", "felipe.costa.Y129@email.com", 2, true, "Felipe", true, false, "Costa", "(11) 91686-5172" },
                    { 129, "130.325.530-35", "gabriela.ferreira.Y130@email.com", 2, true, "Gabriela", true, false, "Ferreira", "(11) 91632-5595" },
                    { 130, "131.422.812-36", "joão.oliveira.Y131@email.com", 2, true, "João", true, false, "Oliveira", "(11) 91889-6005" },
                    { 131, "132.627.165-20", "isabela.oliveira.Y132@email.com", 2, true, "Isabela", true, false, "Oliveira", "(11) 96811-6918" },
                    { 132, "133.944.919-22", "henrique.souza.Y133@email.com", 2, true, "Henrique", true, false, "Souza", "(11) 92689-6311" },
                    { 133, "134.847.122-45", "bruno.rodrigues.Y134@email.com", 2, true, "Bruno", true, false, "Rodrigues", "(11) 94252-8959" },
                    { 134, "135.445.147-69", "ana.rodrigues.Y135@email.com", 2, true, "Ana", true, false, "Rodrigues", "(11) 95725-5528" },
                    { 135, "136.153.362-21", "isabela.lima.Y136@email.com", 2, true, "Isabela", true, false, "Lima", "(11) 99876-7740" },
                    { 136, "137.403.518-48", "daniel.lima.Y137@email.com", 2, true, "Daniel", true, false, "Lima", "(11) 98253-8938" },
                    { 137, "138.609.238-88", "eduarda.souza.Y138@email.com", 2, true, "Eduarda", true, false, "Souza", "(11) 99283-7896" },
                    { 138, "139.790.907-75", "daniel.pereira.Y139@email.com", 2, true, "Daniel", true, false, "Pereira", "(11) 97044-8038" },
                    { 139, "140.117.509-20", "daniel.oliveira.Y140@email.com", 2, true, "Daniel", true, false, "Oliveira", "(11) 92389-9579" },
                    { 140, "141.657.110-27", "isabela.rodrigues.Y141@email.com", 2, true, "Isabela", true, false, "Rodrigues", "(11) 98570-7895" },
                    { 141, "142.602.968-59", "eduarda.lima.Y142@email.com", 2, true, "Eduarda", false, true, "Lima", "(11) 91021-6046" },
                    { 142, "143.908.801-63", "felipe.rodrigues.Y143@email.com", 2, true, "Felipe", false, true, "Rodrigues", "(11) 97631-5428" },
                    { 143, "144.454.448-38", "joão.oliveira.Y144@email.com", 2, true, "João", false, true, "Oliveira", "(11) 99700-9905" },
                    { 144, "145.109.378-67", "carla.souza.Y145@email.com", 2, true, "Carla", false, true, "Souza", "(11) 99357-6878" },
                    { 145, "146.228.712-17", "eduarda.almeida.Y146@email.com", 2, true, "Eduarda", false, true, "Almeida", "(11) 91000-8863" },
                    { 146, "147.937.263-69", "ana.oliveira.Y147@email.com", 2, true, "Ana", false, true, "Oliveira", "(11) 92992-8187" },
                    { 147, "148.706.563-47", "daniel.santos.Y148@email.com", 2, true, "Daniel", false, true, "Santos", "(11) 95151-8683" },
                    { 148, "149.661.897-87", "felipe.oliveira.Y149@email.com", 2, true, "Felipe", false, true, "Oliveira", "(11) 97989-3250" },
                    { 149, "150.689.912-16", "bruno.pereira.Y150@email.com", 2, true, "Bruno", false, true, "Pereira", "(11) 99167-2362" },
                    { 150, "151.189.572-75", "isabela.ferreira.Y151@email.com", 2, true, "Isabela", false, true, "Ferreira", "(11) 96564-9326" },
                    { 151, "152.284.680-76", "ana.lima.Y152@email.com", 2, false, "Ana", true, true, "Lima", "(11) 92717-8496" },
                    { 152, "153.813.310-51", "bruno.souza.Y153@email.com", 2, false, "Bruno", true, true, "Souza", "(11) 98193-8584" },
                    { 153, "154.814.284-29", "henrique.pereira.Y154@email.com", 2, false, "Henrique", true, true, "Pereira", "(11) 96612-8731" },
                    { 154, "155.350.635-37", "gabriela.oliveira.Y155@email.com", 2, false, "Gabriela", true, true, "Oliveira", "(11) 96825-5647" },
                    { 155, "156.990.711-85", "daniel.pereira.Y156@email.com", 2, false, "Daniel", true, true, "Pereira", "(11) 99356-5549" },
                    { 156, "157.316.215-62", "henrique.lima.Y157@email.com", 2, true, "Henrique", true, true, "Lima", "(11) 94752-9792" },
                    { 157, "158.702.645-19", "carla.rodrigues.Y158@email.com", 2, true, "Carla", true, true, "Rodrigues", "(11) 93777-2330" },
                    { 158, "159.388.561-98", "carla.souza.Y159@email.com", 2, true, "Carla", true, true, "Souza", "(11) 91594-4785" },
                    { 159, "160.144.488-58", "bruno.almeida.Y160@email.com", 2, true, "Bruno", true, true, "Almeida", "(11) 93848-8500" },
                    { 160, "161.597.661-87", "henrique.rodrigues.Y161@email.com", 2, true, "Henrique", true, true, "Rodrigues", "(11) 94034-9625" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pessoas_CpfCnpj",
                table: "Pessoas",
                column: "CpfCnpj",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pessoas_IdCondominio",
                table: "Pessoas",
                column: "IdCondominio");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pessoas");
        }
    }
}
