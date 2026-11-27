using System.Net.Http.Headers;

namespace MonogameLibrary.Graphics
{
    /// <summary>
    /// A collection of texture regions and animations created from a single base texture atlas
    /// </summary>
    public class Spritesheet
    {
        #region Members

        private TextureAtlas _textureAtlas;
        private readonly Dictionary<string, Animation> _animations = [];

        #endregion Members




        #region Init

        public Spritesheet(TextureAtlas textureAtlas)
        {
            ArgumentNullException.ThrowIfNull(textureAtlas);

            _textureAtlas = textureAtlas;
        }

        #endregion Init





        #region Sprites

        public Sprite CreateSprite(string regionName)
        {
            return new Sprite(_textureAtlas.GetRegion(regionName));
        }

        public Sprite CreateSprite(int index)
        {
            return new Sprite(_textureAtlas.GetRegion(index));
        }

        #endregion Sprites





        #region Animations

        /// <summary>
        /// Adds an animation to the spritesheet
        /// </summary>
        /// <param name="name">Name to give this animation</param>
        /// <param name="animation">Animation to add</param>
        public void AddAnimation(string name, Animation animation)
        {
            _animations.Add(name, animation);
        }


        /// <summary>
        /// Adds an animation to the spritesheet
        /// </summary>
        /// <param name="name"></param>
        /// <param name="frameDuration"></param>
        /// <param name="frameIndexes"></param>
        public void AddAnimation(string name, TimeSpan frameDuration, params int[] frameIndexes)
        {
            Animation anim = new Animation();

            foreach (int index in frameIndexes)
            {
                anim.AddFrame(_textureAtlas.GetRegion(index), frameDuration);
            }

            _animations.Add(name, anim);
        }




        /// <summary>
        /// Removes the specified animation from this spritesheet
        /// </summary>
        /// <param name="animationName">Name of animation to remove</param>
        /// <returns>True if animation removed</returns>
        public bool RemoveAnimation(string animationName)
        {
            return _animations.Remove(animationName);
        }


        /// <summary>
        /// Gets the specified animation from this spritesheet
        /// </summary>
        /// <param name="animationName">Name of animation to get</param>
        /// <returns>Animation with this name</returns>
        public Animation GetAnimation(string animationName)
        {
            return _animations[animationName];
        }

        #endregion Animations






        #region Utility

        ///// <summary>
        ///// Add an animation to the atlas
        ///// </summary>
        ///// <param name="animEnum"></param>
        ///// <param name="animation"></param>
        //public void AddAnimation(Enum animEnum, Animation animation)
        //{
        //    _animations.Add(animEnum.ToString(), animation);
        //}

        //public bool RemoveAnimation(Enum animEnum)
        //{
        //    return _animations.Remove(animEnum.ToString());
        //}

        //public Animation GetAnimation(Enum animEnum)
        //{
        //    return _animations[animEnum.ToString()];
        //}

        #endregion Utility









        //public void AddAnimation(string name, params AnimationFrame[] frames)
        //{
        //    Animation anim = new Animation();

        //    foreach (AnimationFrame frame in frames)
        //    {
        //        anim.AddFrame(frame.Region, frame.Duration);
        //    }

        //    _animations.Add(name, anim);
        //}




        //public void AddAnimation(string name, TimeSpan frameDrawTime, bool isLooping, params int[] regionIndexes)
        //{
        //    List<AnimationFrame> frames = new List<AnimationFrame>();

        //    foreach (int index in regionIndexes)
        //    {
        //        AnimationFrame frame = new AnimationFrame(_textureAtlas.GetRegion(index), frameDrawTime);
        //        frames.Add(frame);
        //    }

        //    AddAnimation(name, frames, false, false, isLooping);
        //}


        //public void AddAnimation(string name, TimeSpan frameDuration, bool isReversed, bool isPingPong, bool isLooping, params int[] regionIndexes)
        //{
        //    List<AnimationFrame> frames = new List<AnimationFrame>();

        //    foreach (int index in regionIndexes)
        //    {
        //        AnimationFrame frame = new AnimationFrame(_textureAtlas.GetRegion(index), frameDuration);
        //        frames.Add(frame);
        //    }

        //    AddAnimation(name, frames, isReversed, isPingPong, isLooping);
        //}


        //private void AddAnimation(string name, List<AnimationFrame> frames, bool isReversed, bool isPingPong, bool isLooping)
        //{
        //    _animations.Add(name, new Animation(frames, isReversed, isPingPong, isLooping));
        //}


    }
}
