using ProjectADV16_3.Entities;
using ProjectADV16_3.Productions;
using ProjectADV16_3.Services;

namespace ProjectADV16_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            CacheService<Concern> concern = new CacheService<Concern>();
            CacheService<Production> production = new CacheService<Production>();
            CacheService<Recipe> recipe = new CacheService<Recipe>();
        }
    }
}
