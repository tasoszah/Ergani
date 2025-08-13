using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Ergani
{
    /// <summary>
    /// Represents a month report
    /// </summary>
    /// <remarks>Chat-GPT code, forgive me for the names of the members and properties</remarks>
    public class MonthReportResponseModel
    {
        #region Private Members

        /// <summary>
        /// The member of the <see cref="ErgodotiId"/> property
        /// </summary>
        private string? mErgodotiId;

        /// <summary>
        /// The member of the <see cref="PararthmaAa"/> property
        /// </summary>
        private string? mPararthmaAa;

        /// <summary>
        /// The member of the <see cref="Year"/> property
        /// </summary>
        private string? mYear;

        /// <summary>
        /// The member of the <see cref="Month"/> property
        /// </summary>
        private string? mMonth;

        /// <summary>
        /// The member of the <see cref="ErgazomenosType"/> property
        /// </summary>
        private string? mErgazomenosType;

        /// <summary>
        /// The member of the <see cref="Afm"/> property
        /// </summary>
        private string? mAfm;

        /// <summary>
        /// The member of the <see cref="Eponimo"/> property
        /// </summary>
        private string? mEponimo;

        /// <summary>
        /// The member of the <see cref="Onoma"/> property
        /// </summary>
        private string? mOnoma;

        /// <summary>
        /// The member of the <see cref="OnomaPatera"/> property
        /// </summary>
        private string? mOnomaPatera;

        /// <summary>
        /// The member of the <see cref="OnomaMiteras"/> property
        /// </summary>
        private string? mOnomaMiteras;

        /// <summary>
        /// The member of the <see cref="Sex"/> property
        /// </summary>
        private string? mSex;

        /// <summary>
        /// The member of the <see cref="Nationality"/> property
        /// </summary>
        private string? mNationality;

        /// <summary>
        /// The member of the <see cref="MaritalStatus"/> property
        /// </summary>
        private string? mMaritalStatus;

        /// <summary>
        /// The member of the <see cref="ArTeknwn"/> property
        /// </summary>
        private string? mArTeknwn;

        /// <summary>
        /// The member of the <see cref="Amka"/> property
        /// </summary>
        private string? mAmka;

        /// <summary>
        /// The member of the <see cref="EducationLevel"/> property
        /// </summary>
        private string? mEducationLevel;

        /// <summary>
        /// The member of the <see cref="Xarakthsismos"/> property
        /// </summary>
        private string? mXarakthsismos;

        /// <summary>
        /// The member of the <see cref="SxeshApasxolhshs"/> property
        /// </summary>
        private string? mSxeshApasxolhshs;

        /// <summary>
        /// The member of the <see cref="Kathestos"/> property
        /// </summary>
        private string? mKathestos;

        /// <summary>
        /// The member of the <see cref="Step"/> property
        /// </summary>
        private string? mStep;

        /// <summary>
        /// The member of the <see cref="Apodoxes"/> property
        /// </summary>
        private string? mApodoxes;

        /// <summary>
        /// The member of the <see cref="WeekWres"/> property
        /// </summary>
        private string? mWeekWres;

        /// <summary>
        /// The member of the <see cref="HourApodoxes"/> property
        /// </summary>
        private string? mHourApodoxes;

        /// <summary>
        /// The member of the <see cref="Programma"/> property
        /// </summary>
        private string? mProgramma;

        /// <summary>
        /// The member of the <see cref="Responsible"/> property
        /// </summary>
        private string? mResponsible;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnErgasias"/> property
        /// </summary>
        private string? mArithmosHmerwnErgasias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnTilergasias"/> property
        /// </summary>
        private string? mArithmosHmerwnTilergasias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAnapaushsRepo"/> property
        /// </summary>
        private string? mArithmosHmerwnAnapaushsRepo;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnMhErgasias"/> property
        /// </summary>
        private string? mArithmosHmerwnMhErgasias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnKanonikhAdeia"/> property
        /// </summary>
        private string? mArithmosHmerwnKanonikhAdeia;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAimodotikhAdeia"/> property
        /// </summary>
        private string? mArithmosHmerwnAimodotikhAdeia;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaExetasewn"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaExetasewn;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaAxorisApodw"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaAxorisApodw;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaMhrotitas"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaMhrotitas;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnEidikhParoxhProstasiasThsMhrotitas"/> property
        /// </summary>
        private string? mArithmosHmerwnEidikhParoxhProstasiasThsMhrotitas;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaPatrotitas"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaPatrotitas;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaFrontidasPaidiou"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaFrontidasPaidiou;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnGonikhAdeia"/> property
        /// </summary>
        private string? mArithmosHmerwnGonikhAdeia;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaFrontisti"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaFrontisti;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnErgasiasLogoAnoterasVias"/> property
        /// </summary>
        private string? mArithmosHmerwnErgasiasLogoAnoterasVias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaMethodousIatrikwsIpovothoumenhsAnaparagoghs"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaMethodousIatrikwsIpovothoumenhsAnaparagoghs;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaExetasewnProgennitikouElegxou"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaExetasewnProgennitikouElegxou;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaGamou"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaGamou;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaLogwSovarwnNoshmatwnTwnPaidion"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaLogwSovarwnNoshmatwnTwnPaidion;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaLogwNoshliasPaidion"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaLogwNoshliasPaidion;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaMonogoneikonOikogeneion"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaMonogoneikonOikogeneion;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaParakolouthishsSxolikhsEpidosisPaidiou"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaParakolouthishsSxolikhsEpidosisPaidiou;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaAstheneiasPaidiouHAllouExartoumenouMelous"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaAstheneiasPaidiouHAllouExartoumenouMelous;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnApousiaApoErgasiaLogoViasParenoxlisis"/> property
        /// </summary>
        private string? mArithmosHmerwnApousiaApoErgasiaLogoViasParenoxlisis;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAstheneiasAnipaitiokolimaParoxhsErgasias"/> property
        /// </summary>
        private string? mArithmosHmerwnAstheneiasAnipaitiokolimaParoxhsErgasias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaAmea"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaAmea;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaThanatosSyggeneous"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaThanatosSyggeneous;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAdeiaAnhlikwnSpoudastwn"/> property
        /// </summary>
        private string? mArithmosHmerwnAdeiaAnhlikwnSpoudastwn;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnMetaggiseisAimatosHAimokatharsi"/> property
        /// </summary>
        private string? mArithmosHmerwnMetaggiseisAimatosHAimokatharsi;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnEkpaideytikhAdeiaFoithtesKanepGsee"/> property
        /// </summary>
        private string? mArithmosHmerwnEkpaideytikhAdeiaFoithtesKanepGsee;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAids"/> property
        /// </summary>
        private string? mArithmosHmerwnAids;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnEveliktesRythmiseisErgasias"/> property
        /// </summary>
        private string? mArithmosHmerwnEveliktesRythmiseisErgasias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnFrontidaPaidiouLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnFrontidaPaidiouLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnGonikhAdeiaLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnGonikhAdeiaLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAnoterasViasLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnAnoterasViasLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnEveliktesRythmiseisErgasiasLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnEveliktesRythmiseisErgasiasLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnExetaseisProgennitikouLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnExetaseisProgennitikouLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnParakolouthishPaidiouLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnParakolouthishPaidiouLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAlliAdeia"/> property
        /// </summary>
        private string? mArithmosHmerwnAlliAdeia;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnAlliAdeiaLepta"/> property
        /// </summary>
        private string? mArithmosHmerwnAlliAdeiaLepta;

        /// <summary>
        /// The member of the <see cref="ArithmosLeptwn"/> property
        /// </summary>
        private string? mArithmosLeptwn;

        /// <summary>
        /// The member of the <see cref="LeptaYperorias"/> property
        /// </summary>
        private string? mLeptaYperorias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnYperorias"/> property
        /// </summary>
        private string? mArithmosHmerwnYperorias;

        /// <summary>
        /// The member of the <see cref="ArithmosHmerwnKartaErgasias"/> property
        /// </summary>
        private string? mArithmosHmerwnKartaErgasias;

        /// <summary>
        /// The member of the <see cref="ArithmosKyriakwnPsoxe"/> property
        /// </summary>
        private string? mArithmosKyriakwnPsoxe;

        /// <summary>
        /// The member of the <see cref="ArithmosKyriakwnKarta"/> property
        /// </summary>
        private string? mArithmosKyriakwnKarta;

        /// <summary>
        /// The member of the <see cref="SynoloHmerwnAdeiasAsfalish"/> property
        /// </summary>
        private string? mSynoloHmerwnAdeiasAsfalish;

        /// <summary>
        /// The member of the <see cref="SynoloHmerwnAstheneiasAsfalish"/> property
        /// </summary>
        private string? mSynoloHmerwnAstheneiasAsfalish;

        #endregion

        #region Public Properties

        /// <summary>
        /// ErgodotiId
        /// </summary>
        [AllowNull]
        [JsonProperty("f_ergodoti_id")]
        public string ErgodotiId
        {
            get => mErgodotiId ?? string.Empty;
            set => mErgodotiId = value;
        }

        /// <summary>
        /// PararthmaAa
        /// </summary>
        [AllowNull]
        [JsonProperty("f_pararthma_aa")]
        public string PararthmaAa
        {
            get => mPararthmaAa ?? string.Empty;
            set => mPararthmaAa = value;
        }

        /// <summary>
        /// Year
        /// </summary>
        [AllowNull]
        [JsonProperty("f_year")]
        public string Year
        {
            get => mYear ?? string.Empty;
            set => mYear = value;
        }

        /// <summary>
        /// Month
        /// </summary>
        [AllowNull]
        [JsonProperty("f_month")]
        public string Month
        {
            get => mMonth ?? string.Empty;
            set => mMonth = value;
        }

        /// <summary>
        /// ErgazomenosType
        /// </summary>
        [AllowNull]
        [JsonProperty("f_ergazomenos_type")]
        public string ErgazomenosType
        {
            get => mErgazomenosType ?? string.Empty;
            set => mErgazomenosType = value;
        }

        /// <summary>
        /// Afm
        /// </summary>
        [AllowNull]
        [JsonProperty("f_afm")]
        public string Afm
        {
            get => mAfm ?? string.Empty;
            set => mAfm = value;
        }

        /// <summary>
        /// Eponimo
        /// </summary>
        [AllowNull]
        [JsonProperty("f_eponimo")]
        public string Eponimo
        {
            get => mEponimo ?? string.Empty;
            set => mEponimo = value;
        }

        /// <summary>
        /// Onoma
        /// </summary>
        [AllowNull]
        [JsonProperty("f_onoma")]
        public string Onoma
        {
            get => mOnoma ?? string.Empty;
            set => mOnoma = value;
        }

        /// <summary>
        /// OnomaPatera
        /// </summary>
        [AllowNull]
        [JsonProperty("f_onoma_patera")]
        public string OnomaPatera
        {
            get => mOnomaPatera ?? string.Empty;
            set => mOnomaPatera = value;
        }

        /// <summary>
        /// OnomaMiteras
        /// </summary>
        [AllowNull]
        [JsonProperty("f_onoma_miteras")]
        public string OnomaMiteras
        {
            get => mOnomaMiteras ?? string.Empty;
            set => mOnomaMiteras = value;
        }

        /// <summary>
        /// DateBirth
        /// </summary>
        [JsonProperty("f_date_birth")]
        public DateTimeOffset DateBirth { get; set; }

        /// <summary>
        /// Sex
        /// </summary>
        [AllowNull]
        [JsonProperty("f_sex")]
        public string Sex
        {
            get => mSex ?? string.Empty;
            set => mSex = value;
        }

        /// <summary>
        /// Nationality
        /// </summary>
        [AllowNull]
        [JsonProperty("f_nationality")]
        public string Nationality
        {
            get => mNationality ?? string.Empty;
            set => mNationality = value;
        }

        /// <summary>
        /// MaritalStatus
        /// </summary>
        [AllowNull]
        [JsonProperty("f_marital_status")]
        public string MaritalStatus
        {
            get => mMaritalStatus ?? string.Empty;
            set => mMaritalStatus = value;
        }

        /// <summary>
        /// ArTeknwn
        /// </summary>
        [AllowNull]
        [JsonProperty("f_ar_teknwn")]
        public string ArTeknwn
        {
            get => mArTeknwn ?? string.Empty;
            set => mArTeknwn = value;
        }

        /// <summary>
        /// Amka
        /// </summary>
        [AllowNull]
        [JsonProperty("f_amka")]
        public string Amka
        {
            get => mAmka ?? string.Empty;
            set => mAmka = value;
        }

        /// <summary>
        /// EducationLevel
        /// </summary>
        [AllowNull]
        [JsonProperty("f_education_level")]
        public string EducationLevel
        {
            get => mEducationLevel ?? string.Empty;
            set => mEducationLevel = value;
        }

        /// <summary>
        /// Xarakthsismos
        /// </summary>
        [AllowNull]
        [JsonProperty("f_xarakthsismos")]
        public string Xarakthsismos
        {
            get => mXarakthsismos ?? string.Empty;
            set => mXarakthsismos = value;
        }

        /// <summary>
        /// SxeshApasxolhshs
        /// </summary>
        [AllowNull]
        [JsonProperty("f_sxesh_apasxolhshs")]
        public string SxeshApasxolhshs
        {
            get => mSxeshApasxolhshs ?? string.Empty;
            set => mSxeshApasxolhshs = value;
        }

        /// <summary>
        /// Kathestos
        /// </summary>
        [AllowNull]
        [JsonProperty("f_kathestos")]
        public string Kathestos
        {
            get => mKathestos ?? string.Empty;
            set => mKathestos = value;
        }

        /// <summary>
        /// Step
        /// </summary>
        [AllowNull]
        [JsonProperty("f_step")]
        public string Step
        {
            get => mStep ?? string.Empty;
            set => mStep = value;
        }

        /// <summary>
        /// Apodoxes
        /// </summary>
        [AllowNull]
        [JsonProperty("f_apodoxes")]
        public string Apodoxes
        {
            get => mApodoxes ?? string.Empty;
            set => mApodoxes = value;
        }

        /// <summary>
        /// WeekWres
        /// </summary>
        [AllowNull]
        [JsonProperty("f_week_wres")]
        public string WeekWres
        {
            get => mWeekWres ?? string.Empty;
            set => mWeekWres = value;
        }

        /// <summary>
        /// HourApodoxes
        /// </summary>
        [AllowNull]
        [JsonProperty("f_hour_apodoxes")]
        public string HourApodoxes
        {
            get => mHourApodoxes ?? string.Empty;
            set => mHourApodoxes = value;
        }

        /// <summary>
        /// Programma
        /// </summary>
        [AllowNull]
        [JsonProperty("f_programma")]
        public string Programma
        {
            get => mProgramma ?? string.Empty;
            set => mProgramma = value;
        }

        /// <summary>
        /// Responsible
        /// </summary>
        [AllowNull]
        [JsonProperty("f_responsible")]
        public string Responsible
        {
            get => mResponsible ?? string.Empty;
            set => mResponsible = value;
        }

        /// <summary>
        /// DateProslipsis
        /// </summary>
        [JsonProperty("f_date_proslipsis")]
        public DateTimeOffset DateProslipsis { get; set; }

        /// <summary>
        /// ArithmosHmerwnErgasias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_ergasias")]
        public string ArithmosHmerwnErgasias
        {
            get => mArithmosHmerwnErgasias ?? string.Empty;
            set => mArithmosHmerwnErgasias = value;
        }

        /// <summary>
        /// ArithmosHmerwnTilergasias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_tilergasias")]
        public string ArithmosHmerwnTilergasias
        {
            get => mArithmosHmerwnTilergasias ?? string.Empty;
            set => mArithmosHmerwnTilergasias = value;
        }

        /// <summary>
        /// ArithmosHmerwnAnapaushsRepo
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_anapaushs_repo")]
        public string ArithmosHmerwnAnapaushsRepo
        {
            get => mArithmosHmerwnAnapaushsRepo ?? string.Empty;
            set => mArithmosHmerwnAnapaushsRepo = value;
        }

        /// <summary>
        /// ArithmosHmerwnMhErgasias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_mh_ergasias")]
        public string ArithmosHmerwnMhErgasias
        {
            get => mArithmosHmerwnMhErgasias ?? string.Empty;
            set => mArithmosHmerwnMhErgasias = value;
        }

        /// <summary>
        /// ArithmosHmerwnKanonikhAdeia
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_kanonikh_adeia")]
        public string ArithmosHmerwnKanonikhAdeia
        {
            get => mArithmosHmerwnKanonikhAdeia ?? string.Empty;
            set => mArithmosHmerwnKanonikhAdeia = value;
        }

        /// <summary>
        /// ArithmosHmerwnAimodotikhAdeia
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_aimodotikh_adeia")]
        public string ArithmosHmerwnAimodotikhAdeia
        {
            get => mArithmosHmerwnAimodotikhAdeia ?? string.Empty;
            set => mArithmosHmerwnAimodotikhAdeia = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaExetasewn
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_exetasewn")]
        public string ArithmosHmerwnAdeiaExetasewn
        {
            get => mArithmosHmerwnAdeiaExetasewn ?? string.Empty;
            set => mArithmosHmerwnAdeiaExetasewn = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaAxorisApodw
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_axoris_apodw")]
        public string ArithmosHmerwnAdeiaAxorisApodw
        {
            get => mArithmosHmerwnAdeiaAxorisApodw ?? string.Empty;
            set => mArithmosHmerwnAdeiaAxorisApodw = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaMhrotitas
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_mhrotitas")]
        public string ArithmosHmerwnAdeiaMhrotitas
        {
            get => mArithmosHmerwnAdeiaMhrotitas ?? string.Empty;
            set => mArithmosHmerwnAdeiaMhrotitas = value;
        }

        /// <summary>
        /// ArithmosHmerwnEidikhParoxhProstasiasThsMhrotitas
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_eidikh_paroxh_prostasias_ths_mhrotitas")]
        public string ArithmosHmerwnEidikhParoxhProstasiasThsMhrotitas
        {
            get => mArithmosHmerwnEidikhParoxhProstasiasThsMhrotitas ?? string.Empty;
            set => mArithmosHmerwnEidikhParoxhProstasiasThsMhrotitas = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaPatrotitas
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_patrotitas")]
        public string ArithmosHmerwnAdeiaPatrotitas
        {
            get => mArithmosHmerwnAdeiaPatrotitas ?? string.Empty;
            set => mArithmosHmerwnAdeiaPatrotitas = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaFrontidasPaidiou
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_frontidas_paidiou")]
        public string ArithmosHmerwnAdeiaFrontidasPaidiou
        {
            get => mArithmosHmerwnAdeiaFrontidasPaidiou ?? string.Empty;
            set => mArithmosHmerwnAdeiaFrontidasPaidiou = value;
        }

        /// <summary>
        /// ArithmosHmerwnGonikhAdeia
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_gonikh_adeia")]
        public string ArithmosHmerwnGonikhAdeia
        {
            get => mArithmosHmerwnGonikhAdeia ?? string.Empty;
            set => mArithmosHmerwnGonikhAdeia = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaFrontisti
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_frontisti")]
        public string ArithmosHmerwnAdeiaFrontisti
        {
            get => mArithmosHmerwnAdeiaFrontisti ?? string.Empty;
            set => mArithmosHmerwnAdeiaFrontisti = value;
        }

        /// <summary>
        /// ArithmosHmerwnErgasiasLogoAnoterasVias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_ergasias_logo_anoteras_vias")]
        public string ArithmosHmerwnErgasiasLogoAnoterasVias
        {
            get => mArithmosHmerwnErgasiasLogoAnoterasVias ?? string.Empty;
            set => mArithmosHmerwnErgasiasLogoAnoterasVias = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaMethodousIatrikwsIpovothoumenhsAnaparagoghs
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_methodous_iatrikws_ipovothoumenhs_anaparagoghs")]
        public string ArithmosHmerwnAdeiaMethodousIatrikwsIpovothoumenhsAnaparagoghs
        {
            get => mArithmosHmerwnAdeiaMethodousIatrikwsIpovothoumenhsAnaparagoghs ?? string.Empty;
            set => mArithmosHmerwnAdeiaMethodousIatrikwsIpovothoumenhsAnaparagoghs = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaExetasewnProgennitikouElegxou
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_exetasewn_progennitikou_elegxou")]
        public string ArithmosHmerwnAdeiaExetasewnProgennitikouElegxou
        {
            get => mArithmosHmerwnAdeiaExetasewnProgennitikouElegxou ?? string.Empty;
            set => mArithmosHmerwnAdeiaExetasewnProgennitikouElegxou = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaGamou
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_gamou")]
        public string ArithmosHmerwnAdeiaGamou
        {
            get => mArithmosHmerwnAdeiaGamou ?? string.Empty;
            set => mArithmosHmerwnAdeiaGamou = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaLogwSovarwnNoshmatwnTwnPaidion
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_logw_sovarwn_noshmatwn_twn_paidion")]
        public string ArithmosHmerwnAdeiaLogwSovarwnNoshmatwnTwnPaidion
        {
            get => mArithmosHmerwnAdeiaLogwSovarwnNoshmatwnTwnPaidion ?? string.Empty;
            set => mArithmosHmerwnAdeiaLogwSovarwnNoshmatwnTwnPaidion = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaLogwNoshliasPaidion
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_logw_noshlias_paidion")]
        public string ArithmosHmerwnAdeiaLogwNoshliasPaidion
        {
            get => mArithmosHmerwnAdeiaLogwNoshliasPaidion ?? string.Empty;
            set => mArithmosHmerwnAdeiaLogwNoshliasPaidion = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaMonogoneikonOikogeneion
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_monogoneikon_oikogeneion")]
        public string ArithmosHmerwnAdeiaMonogoneikonOikogeneion
        {
            get => mArithmosHmerwnAdeiaMonogoneikonOikogeneion ?? string.Empty;
            set => mArithmosHmerwnAdeiaMonogoneikonOikogeneion = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaParakolouthishsSxolikhsEpidosisPaidiou
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_parakolouthishs_sxolikhs_epidosis_paidiou")]
        public string ArithmosHmerwnAdeiaParakolouthishsSxolikhsEpidosisPaidiou
        {
            get => mArithmosHmerwnAdeiaParakolouthishsSxolikhsEpidosisPaidiou ?? string.Empty;
            set => mArithmosHmerwnAdeiaParakolouthishsSxolikhsEpidosisPaidiou = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaAstheneiasPaidiouHAllouExartoumenouMelous
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_astheneias_paidiou_h_allou_exartoumenou_melous")]
        public string ArithmosHmerwnAdeiaAstheneiasPaidiouHAllouExartoumenouMelous
        {
            get => mArithmosHmerwnAdeiaAstheneiasPaidiouHAllouExartoumenouMelous ?? string.Empty;
            set => mArithmosHmerwnAdeiaAstheneiasPaidiouHAllouExartoumenouMelous = value;
        }

        /// <summary>
        /// ArithmosHmerwnApousiaApoErgasiaLogoViasParenoxlisis
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_apousia_apo_ergasia_logo_vias_parenoxlisis")]
        public string ArithmosHmerwnApousiaApoErgasiaLogoViasParenoxlisis
        {
            get => mArithmosHmerwnApousiaApoErgasiaLogoViasParenoxlisis ?? string.Empty;
            set => mArithmosHmerwnApousiaApoErgasiaLogoViasParenoxlisis = value;
        }

        /// <summary>
        /// ArithmosHmerwnAstheneiasAnipaitiokolimaParoxhsErgasias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_astheneias_anipaitiokolima_paroxhs_ergasias")]
        public string ArithmosHmerwnAstheneiasAnipaitiokolimaParoxhsErgasias
        {
            get => mArithmosHmerwnAstheneiasAnipaitiokolimaParoxhsErgasias ?? string.Empty;
            set => mArithmosHmerwnAstheneiasAnipaitiokolimaParoxhsErgasias = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaAmea
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_amea")]
        public string ArithmosHmerwnAdeiaAmea
        {
            get => mArithmosHmerwnAdeiaAmea ?? string.Empty;
            set => mArithmosHmerwnAdeiaAmea = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaThanatosSyggeneous
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_thanatos_syggeneous")]
        public string ArithmosHmerwnAdeiaThanatosSyggeneous
        {
            get => mArithmosHmerwnAdeiaThanatosSyggeneous ?? string.Empty;
            set => mArithmosHmerwnAdeiaThanatosSyggeneous = value;
        }

        /// <summary>
        /// ArithmosHmerwnAdeiaAnhlikwnSpoudastwn
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_adeia_anhlikwn_spoudastwn")]
        public string ArithmosHmerwnAdeiaAnhlikwnSpoudastwn
        {
            get => mArithmosHmerwnAdeiaAnhlikwnSpoudastwn ?? string.Empty;
            set => mArithmosHmerwnAdeiaAnhlikwnSpoudastwn = value;
        }

        /// <summary>
        /// ArithmosHmerwnMetaggiseisAimatosHAimokatharsi
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_metaggiseis_aimatos_h_aimokatharsi")]
        public string ArithmosHmerwnMetaggiseisAimatosHAimokatharsi
        {
            get => mArithmosHmerwnMetaggiseisAimatosHAimokatharsi ?? string.Empty;
            set => mArithmosHmerwnMetaggiseisAimatosHAimokatharsi = value;
        }

        /// <summary>
        /// ArithmosHmerwnEkpaideytikhAdeiaFoithtesKanepGsee
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_ekpaideytikh_adeia_foithtes_KANEP_GSEE")]
        public string ArithmosHmerwnEkpaideytikhAdeiaFoithtesKanepGsee
        {
            get => mArithmosHmerwnEkpaideytikhAdeiaFoithtesKanepGsee ?? string.Empty;
            set => mArithmosHmerwnEkpaideytikhAdeiaFoithtesKanepGsee = value;
        }

        /// <summary>
        /// ArithmosHmerwnAids
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_aids")]
        public string ArithmosHmerwnAids
        {
            get => mArithmosHmerwnAids ?? string.Empty;
            set => mArithmosHmerwnAids = value;
        }

        /// <summary>
        /// ArithmosHmerwnEveliktesRythmiseisErgasias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_eveliktes_rythmiseis_ergasias")]
        public string ArithmosHmerwnEveliktesRythmiseisErgasias
        {
            get => mArithmosHmerwnEveliktesRythmiseisErgasias ?? string.Empty;
            set => mArithmosHmerwnEveliktesRythmiseisErgasias = value;
        }

        /// <summary>
        /// ArithmosHmerwnFrontidaPaidiouLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_frontida_paidiou_lepta")]
        public string ArithmosHmerwnFrontidaPaidiouLepta
        {
            get => mArithmosHmerwnFrontidaPaidiouLepta ?? string.Empty;
            set => mArithmosHmerwnFrontidaPaidiouLepta = value;
        }

        /// <summary>
        /// ArithmosHmerwnGonikhAdeiaLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_gonikh_adeia_lepta")]
        public string ArithmosHmerwnGonikhAdeiaLepta
        {
            get => mArithmosHmerwnGonikhAdeiaLepta ?? string.Empty;
            set => mArithmosHmerwnGonikhAdeiaLepta = value;
        }

        /// <summary>
        /// ArithmosHmerwnAnoterasViasLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_anoteras_vias_lepta")]
        public string ArithmosHmerwnAnoterasViasLepta
        {
            get => mArithmosHmerwnAnoterasViasLepta ?? string.Empty;
            set => mArithmosHmerwnAnoterasViasLepta = value;
        }

        /// <summary>
        /// ArithmosHmerwnEveliktesRythmiseisErgasiasLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_eveliktes_rythmiseis_ergasias_lepta")]
        public string ArithmosHmerwnEveliktesRythmiseisErgasiasLepta
        {
            get => mArithmosHmerwnEveliktesRythmiseisErgasiasLepta ?? string.Empty;
            set => mArithmosHmerwnEveliktesRythmiseisErgasiasLepta = value;
        }

        /// <summary>
        /// ArithmosHmerwnExetaseisProgennitikouLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_exetaseis_progennitikou_lepta")]
        public string ArithmosHmerwnExetaseisProgennitikouLepta
        {
            get => mArithmosHmerwnExetaseisProgennitikouLepta ?? string.Empty;
            set => mArithmosHmerwnExetaseisProgennitikouLepta = value;
        }

        /// <summary>
        /// ArithmosHmerwnParakolouthishPaidiouLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_parakolouthish_paidiou_lepta")]
        public string ArithmosHmerwnParakolouthishPaidiouLepta
        {
            get => mArithmosHmerwnParakolouthishPaidiouLepta ?? string.Empty;
            set => mArithmosHmerwnParakolouthishPaidiouLepta = value;
        }

        /// <summary>
        /// ArithmosHmerwnAlliAdeia
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_alli_adeia")]
        public string ArithmosHmerwnAlliAdeia
        {
            get => mArithmosHmerwnAlliAdeia ?? string.Empty;
            set => mArithmosHmerwnAlliAdeia = value;
        }

        /// <summary>
        /// ArithmosHmerwnAlliAdeiaLepta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_alli_adeia_lepta")]
        public string ArithmosHmerwnAlliAdeiaLepta
        {
            get => mArithmosHmerwnAlliAdeiaLepta ?? string.Empty;
            set => mArithmosHmerwnAlliAdeiaLepta = value;
        }

        /// <summary>
        /// ArithmosLeptwn
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_leptwn")]
        public string ArithmosLeptwn
        {
            get => mArithmosLeptwn ?? string.Empty;
            set => mArithmosLeptwn = value;
        }

        /// <summary>
        /// LeptaYperorias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_lepta_yperorias")]
        public string LeptaYperorias
        {
            get => mLeptaYperorias ?? string.Empty;
            set => mLeptaYperorias = value;
        }

        /// <summary>
        /// ArithmosHmerwnYperorias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_yperorias")]
        public string ArithmosHmerwnYperorias
        {
            get => mArithmosHmerwnYperorias ?? string.Empty;
            set => mArithmosHmerwnYperorias = value;
        }

        /// <summary>
        /// ArithmosHmerwnKartaErgasias
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_hmerwn_karta_ergasias")]
        public string ArithmosHmerwnKartaErgasias
        {
            get => mArithmosHmerwnKartaErgasias ?? string.Empty;
            set => mArithmosHmerwnKartaErgasias = value;
        }

        /// <summary>
        /// ArithmosKyriakwnPsoxe
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_kyriakwn_psoxe")]
        public string ArithmosKyriakwnPsoxe
        {
            get => mArithmosKyriakwnPsoxe ?? string.Empty;
            set => mArithmosKyriakwnPsoxe = value;
        }

        /// <summary>
        /// ArithmosKyriakwnKarta
        /// </summary>
        [AllowNull]
        [JsonProperty("f_arithmos_kyriakwn_karta")]
        public string ArithmosKyriakwnKarta
        {
            get => mArithmosKyriakwnKarta ?? string.Empty;
            set => mArithmosKyriakwnKarta = value;
        }

        /// <summary>
        /// SynoloHmerwnAdeiasAsfalish
        /// </summary>
        [AllowNull]
        [JsonProperty("f_synolo_hmerwn_adeias_asfalish")]
        public string SynoloHmerwnAdeiasAsfalish
        {
            get => mSynoloHmerwnAdeiasAsfalish ?? string.Empty;
            set => mSynoloHmerwnAdeiasAsfalish = value;
        }

        /// <summary>
        /// SynoloHmerwnAstheneiasAsfalish
        /// </summary>
        [AllowNull]
        [JsonProperty("f_synolo_hmerwn_astheneias_asfalish")]
        public string SynoloHmerwnAstheneiasAsfalish
        {
            get => mSynoloHmerwnAstheneiasAsfalish ?? string.Empty;
            set => mSynoloHmerwnAstheneiasAsfalish = value;
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Default constructor
        /// </summary>
        public MonthReportResponseModel() : base()
        {

        }

        #endregion
    }
}
