namespace gaddammd_RecipeExplorerApplication;

public partial class RecipePage : ContentPage
{
	public List<Recipe> recipeList = new List<Recipe>() 
	{
        new Recipe(){ Title="Fried Pierogi or Chebureki with Beetroot Salad",
            ImageName ="item1.jpg",
            Cuisine="Polish",
            PrepTime="45 mins",
            Ingredients="1 cup all-purpose flour\n" +
                        "1/2 cup warm water\n" +
                        "1/4 teaspoon salt\n" +
                        "1 tablespoon vegetable oil\n" +
                        "1 cup mashed potatoes\n" +
                        "1/2 cup sauerkraut, drained and chopped\n" +
                        "1/4 cup diced onion\n" +
                        "Salt and pepper to taste\n" +
                        "Vegetable oil for frying",
            Instructions="1. In a mixing bowl, combine the flour, warm water, salt, and vegetable oil. Mix until a dough forms. Knead the dough on a floured surface for about 5 minutes until smooth. Cover and let it rest for 30 minutes.\n" +
                         "2. In another bowl, mix the mashed potatoes, sauerkraut, diced onion, salt, and pepper to make the filling.\n" +
                         "3. Roll out the dough on a floured surface to about 1/8 inch thickness. Cut out circles using a glass or cookie cutter (about 3 inches in diameter).\n" +
                         "4. Place a spoonful of the filling in the center of each dough circle. Fold the dough over to create a half-moon shape and press the edges together to seal.\n" +
                         "5. Heat vegetable oil in a frying pan over medium heat. Fry the pierogi in batches until golden brown on both sides, about 2-3 minutes per side. Drain on paper towels.\n" +
                         "6. Serve hot with beetroot salad on the side.",
            Description ="Crispy, pan-fried savory dumplings served with a dollop of cool sour cream and a warm, earthy beetroot salad. This dish is a hearty and traditional meal."},
        new Recipe(){ Title="Grilled Chicken & Avocado Salad with Honey-Mustard Dressing",
            ImageName ="item2.jpg",
            Cuisine="American",
            PrepTime="30 mins",
            Ingredients="2 boneless, skinless chicken breasts\n" +
                        "1 tablespoon olive oil\n" +
                        "Salt and pepper to taste\n" +
                        "4 cups mixed salad greens\n" +
                        "1 avocado, sliced\n" +
                        "1/2 cup cherry tomatoes, halved\n" +
                        "1/4 cup red onion, thinly sliced\n" +
                        "1/4 cup crumbled feta cheese (optional)\n" +
                        "For the dressing:\n" +
                        "2 tablespoons Dijon mustard\n" +
                        "1 tablespoon honey\n" +
                        "1/4 cup olive oil\n" +
                        "2 tablespoons apple cider vinegar\n" +
                        "Salt and pepper to taste",
            Instructions="1. Preheat the grill to medium-high heat. Brush the chicken breasts with olive oil and season with salt and pepper.\n" +
                         "2. Grill the chicken for about 6-7 minutes per side, or until fully cooked and juices run clear. Remove from grill and let rest for a few minutes before slicing.\n" +
                         "3. In a large salad bowl, combine the mixed greens, sliced avocado, cherry tomatoes, red onion, and feta cheese if using.\n" +
                         "4. In a small bowl, whisk together the Dijon mustard, honey, olive oil, apple cider vinegar, salt, and pepper to make the dressing.\n" +
                         "5. Slice the grilled chicken and add it to the salad. Drizzle with the honey-mustard dressing and toss to combine.\n" +
                         "6. Serve immediately.",
            Description ="A fresh and protein-rich salad featuring tender grilled chicken and creamy avocado, topped with a tangy and sweet honey-mustard vinaigrette. It's a healthy and satisfying meal."},
        new Recipe(){ Title="Spicy Seafood and Noodle Soup (similar to Laksa or Vietnamese Bún)",
            ImageName ="item3.jpg",
            Cuisine="Asian",
            PrepTime="40 mins",
            Ingredients="200g rice noodles\n" +
                        "200g mixed seafood (shrimp, squid, fish fillets)\n" +
                        "1 tablespoon vegetable oil\n" +
                        "1 onion, chopped\n" +
                        "Fresh cilantro and lime wedges for garnish",
            Instructions="1. Cook the rice noodles according to package instructions. Drain and set aside.\n" +
                         "2. In a large pot, heat the vegetable oil over medium heat. Add the chopped onion, garlic, and ginger, and sauté until fragrant and the onion is translucent.\n" +
                         "3. Stir in the red curry paste and cook for another minute.",
            Description ="A fragrant and spicy noodle soup featuring soft rice vermicelli and savory seafood/meat, served in a rich, chili-infused broth. It's a comforting and authentic Southeast Asian dish."},
        new Recipe(){ Title="Hasselback Potatoes with Caramelized Onions and Pepper Relish",
            ImageName ="item4.jpg",
            Cuisine="European",
            PrepTime="1 hr",
            Ingredients="4 large potatoes\n" +
                        "2 tablespoons olive oil\n" +
                        "Salt and pepper to taste\n" +
                        "2 large onions, thinly sliced",
            Instructions="1. Preheat the oven to 425°F (220°C).\n" +
                         "2. Wash and dry the potatoes. Make thin, even slices across each potato, being careful not to cut all the way through. Place the potatoes on a baking sheet.\n" +
                         "3. Drizzle the potatoes with olive oil and season with salt and pepper. Bake in the preheated oven for 45-60 minutes, or until the potatoes are crispy on the outside and tender on the inside.",
            Description ="Whole baked potatoes thinly sliced and buttered for maximum crispiness, served alongside sweet caramelized red onions and a fresh, bright bell pepper relish. A simple yet elegant vegetarian meal."},
        new Recipe(){ Title="Salted Egg Yolk Chicken/Dory with White Rice",
            ImageName ="item5.jpg",
            Cuisine="Singaporean/Malaysian",
            PrepTime="35 mins",
            Ingredients="500g chicken breast or dory fillets, cut into bite-sized pieces\n" +
                        "2 salted egg yolks, mashed\n" +
                        "1/2 cup cornstarch\n" +
                        "1/4 cup all-purpose flour\n" +
                        "Cooked white rice for serving",
            Instructions="1. In a mixing bowl, combine the cornstarch, all-purpose flour, baking powder, and water to make a batter. The batter should be thick enough to coat the chicken or dory pieces.\n" +
                         "2. Heat vegetable oil in a deep frying pan over medium-high heat. Dip each piece of chicken or dory into the batter, allowing any excess to drip off, and carefully place it into the hot oil. Fry in batches until golden brown and cooked through, about 4-5 minutes per batch. Remove and drain on paper towels.\n" +
                         "3. In another pan, melt the butter over medium heat. Add the chopped onion, minced garlic, and sliced red chili (if using). Sauté until fragrant and the onion is translucent.",
            Description ="A popular and decadent dish featuring crispy, battered protein coated in a rich, creamy, and umami-packed salted egg yolk sauce. It is served with a portion of steamed white rice."}
    };
	public RecipePage()
	{
		InitializeComponent();
		LvRecipes.ItemsSource = recipeList;
	}

    private void LvRecipes_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
      var selectedItem =  e.CurrentSelection.FirstOrDefault() as Recipe;
      if (selectedItem == null) return;
      Navigation.PushAsync(new RecipeDetailPage(selectedItem));
      ((CollectionView)sender).SelectedItem = null;
    }
}