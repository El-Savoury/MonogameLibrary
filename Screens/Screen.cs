using MonogameLibrary.Graphics;

namespace MonogameLibrary.Screens
{
    /// <summary>
    /// Designated area for drawing game elements
    /// </summary>
    public abstract class Screen
    {
        #region rMembers
        public RenderTarget2D RenderTarget { get; set; }
        public SpriteBatchOptions SpriteBatchOptions { get; private set; }
        public int Width { get; }
        public int Height { get; }
        public Vector2 Position { get; set; }
        public bool IsUpdateWhenInactive { get; set; } = false;
        public bool IsVisibleWhenInactive { get; set; } = false;
        public Color BackgroundColour { get; set; } = Color.Transparent;
        public Rectangle Bounds => new Rectangle((int)Position.X, (int)Position.Y, Width, Height);

        #endregion rMembers






        #region rInit

        /// <summary>
        /// Creates a new screen
        /// </summary>
        /// <param name="graphics"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        public Screen(GraphicsDeviceManager graphics, int width, int height)
        {
            Width = width;
            Height = height;
            RenderTarget = new RenderTarget2D(graphics.GraphicsDevice, width, height);
            SpriteBatchOptions = new SpriteBatchOptions();
        }


        /// <summary>
        /// Load content for this screen
        /// </summary>
        public virtual void LoadContent(ContentManager content) { }


        /// <summary>
        /// Called when the screen is activated
        /// </summary>
        public virtual void OnActivate() { }


        /// <summary>
        /// Called when the screen is deactivated
        /// </summary>
        public virtual void OnDeactivate() { }

        #endregion rInit





        #region rUpdate

        /// <summary>
        /// Update the screen
        /// </summary>
        /// <param name="gameTime">Frame time</param>
        public abstract void Update(GameTime gameTime);

        #endregion rUpdate






        #region rDraw

        ///// <summary>
        ///// Draws this screen
        ///// </summary>
        ///// <param name="graphicsDevice"></param>
        ///// <param name="spriteBatch"></param>
        ///// <returns></returns>
        //public abstract RenderTarget2D DrawToRenderTarget(GraphicsDevice graphicsDevice, SpriteBatch spriteBatch);

        public abstract void Draw(SpriteBatch spriteBatch);


        /// <summary>
        /// Starts a spritebatch for this screen using specified spritebatch options
        /// </summary>
        /// <param name="spriteBatch"></param>
        /// <param name="options"></param>
        public virtual void BeginSpritebatch(SpriteBatch spriteBatch, SpriteBatchOptions options)
        {
            spriteBatch.Begin(options.SortMode,
                                        options.BlendState,
                                        options.SamplerState,
                                        options.DepthStencilState,
                                        options.RasterizerState);
        }
        

        /// <summary>
        /// Ends the spritebatch for this screen
        /// </summary>
        /// <param name="spriteBatch"></param>
        public virtual void EndSpriteBatch(SpriteBatch spriteBatch)
        {
            spriteBatch.End();
        }
 
        #endregion rDraw      

    }
}