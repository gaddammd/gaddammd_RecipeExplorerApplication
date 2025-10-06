namespace gaddammd_RecipeExplorerApplication;

public partial class RecipeDetailPage : ContentPage
{
	public RecipeDetailPage(Recipe item)
	{
		InitializeComponent();
		RecipeImage.Source=item.ImageName;
		LblRecipeTitle.Text=item.Title;
        LblRecipeCuisine.Text=item.Cuisine;
        LblRecipePrepTime.Text=item.PrepTime;
        LblRecipeIngredients.Text=item.Ingredients;
        LblRecipeInstructions.Text=item.Instructions;
		LblRecipeDesc.Text=item.Description;
	}
}