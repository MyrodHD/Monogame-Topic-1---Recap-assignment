using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Monogame_Topic_1___Recap_assignment
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        Texture2D backgroundTexture;
        Rectangle backgroundRect;

        Texture2D programmingLanguage1;
        Rectangle programmingRect1;

        Texture2D programmingLanguage2;
        Rectangle programmingRect2;

        Texture2D programmingLanguage3;
        Rectangle programmingRect3;

        Texture2D programmingLanguage4;
        Rectangle programmingRect4;

        SpriteFont computerFont;
        float rotation;

        List<Texture2D> programmingLanguageTextures = new List<Texture2D>();
        Random generator = new Random();

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            Window.Title = "Epic Assignment";
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 500;
            _graphics.ApplyChanges();

            programmingRect1 = new Rectangle(generator.Next(25, 600), generator.Next(25, 475), 110, 110);
            programmingRect2 = new Rectangle(generator.Next(25, 600), generator.Next(25, 475), 110, 110);
            programmingRect3 = new Rectangle(generator.Next(25, 600), generator.Next(25, 475), 110, 110);
            programmingRect4 = new Rectangle(generator.Next(25, 600), generator.Next(25, 475), 110, 110);
            backgroundRect = new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            rotation = (float)generator.NextDouble() * 2 * (float)Math.PI;

            backgroundTexture = Content.Load<Texture2D>("Images/code_background");

            programmingLanguage1 = Content.Load<Texture2D>("Images/programming_language_c#");
            programmingLanguage2 = Content.Load<Texture2D>("Images/programming_language_c++");
            programmingLanguage3 = Content.Load<Texture2D>("Images/programming_language_javascript");
            programmingLanguage4 = Content.Load<Texture2D>("Images/programming_language_python");

            computerFont = Content.Load<SpriteFont>("Fonts/ComputerFont");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            _spriteBatch.Draw(backgroundTexture, backgroundRect, Color.White);

            _spriteBatch.Draw(programmingLanguage1, programmingRect1, null, Color.White * 0.4F, rotation, new Vector2(programmingLanguage1.Width / 2, programmingLanguage1.Height / 2), SpriteEffects.None, 1f);

            _spriteBatch.Draw(programmingLanguage2, programmingRect2, null, Color.White * 0.4F, rotation, new Vector2(programmingLanguage2.Width / 2, programmingLanguage2.Height / 2), SpriteEffects.None, 1f);

            _spriteBatch.Draw(programmingLanguage3, programmingRect3, null, Color.White * 0.4F, rotation, new Vector2(programmingLanguage3.Width / 2, programmingLanguage3.Height / 2), SpriteEffects.None, 1f);

            _spriteBatch.Draw(programmingLanguage4, programmingRect4, null, Color.White * 0.4F, rotation, new Vector2(programmingLanguage4.Width / 2, programmingLanguage4.Height / 2), SpriteEffects.None, 1f);

            _spriteBatch.DrawString(computerFont, "Programming is Cool", new Vector2(250,10), Color.White);

            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
