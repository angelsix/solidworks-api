using System;
using System.Collections.Generic;
using SolidWorks.Interop.sldworks;

namespace AngelSix.SolidDna
{
    /*
     *  NOTE: Outstanding question to SolidWorks...
     * 

        From the feature, I then need to get the specific feature. This is where the fun begins.
 
        I call feature. GetTypeName2 to get the type. Then from this list http://help.solidworks.com/2020/english/api/sldworksapi/SOLIDWORKS.Interop.sldworks~SOLIDWORKS.Interop.sldworks.IFeature~GetTypeName2.html I figure out what type of feature I should expect from GetSpecificFeature2.
 
        I’ve mapped everything then I come to check out the document for GetSpecificFeature2 http://help.solidworks.com/2020/english/api/sldworksapi/SOLIDWORKS.Interop.sldworks~SOLIDWORKS.Interop.sldworks.IFeature~GetSpecificFeature2.html
 
        It states it returns IAttribute, IBodyFolder etc... Now this list doesn’t match up. 
 
        GetTypeName2 never returns any possible name that would result in it being any of the following types:
 
        IComponent2, IConfiguration, IDimXpertAnnotation, IDimXpertFeature, IFlatPatternFolder, IHoleTable, IMateEntity2, IMateInPlace, IPunchTable, ISheet, ISheetMetalFolder and IView
 
        And on the opposite side, we have specific feature names that map to the following interfaces that are not mentioned in the GetSpecificFeature2 list
 
        IMotionStudyResults, ISketchBlockInstance,  apparently doesn’t return from the GetSpecificFeature2 call
 
        So my questions are:
 
        1. If I call GetSpecificFeature2 on a selected motion study result or sketch block instance, will it work or fail? If it fails, how do we get those 2 specific instances?
        2. What are the expected results for GetTypeName2 on the missing types that can be selected, like a Mate entity, hole table, flat pattern folder etc... in order to identify them as specific types? 
 
    */

    /// <summary>
    /// Represents a SolidWorks feature of any type.
    /// NOTE: This is a SharedSolidDnaObject so the passed 
    /// in COM object should be final disposed by the <see cref="SelectedObject"/> parent
    /// 
    /// TODO: See if we can add support for non-interface types
    ///        
    ///       AsmExploder (AssemblyExplodedView), CompExplodeStep (AssemblyExplodeStep), Bending (Flex),
    ///       BodyExplodeStep (MultiBodyPartExplodeStep), Deform, Imported, GridFeature (Grid),
    ///       AEMTorsionalSpring (TorsionalSpring), FormToolInstance (FormTool), BlendRefSurface (Surface-Loft),
    ///       PrtExploder (MultiBodyPartExplodedView), RefSurface (Surface-Imported),
    ///       SweepRefSurface (Surface-Sweep), UnTrimRefSurf (Surface-Untrim), MateGroup (MateGroup), Weldment (Weldment)
    /// </summary>
    public partial class ModelFeature : SharedSolidDnaObject<Feature>
    {
        #region Protected Members

        /// <summary>
        /// The specific feature for this feature, if any
        /// </summary>
        protected SolidDnaObject<object> mSpecificFeature;

        /// <summary>
        /// The feature data for this feature, if any
        /// </summary>
        protected SolidDnaObject<object> mFeatureData;

        #endregion  Protected Members

        #region Public Properties

        /// <summary>
        /// The specific type of this feature
        /// </summary>
        public ModelFeatureType FeatureType => this.SpecificFeatureType();

        /// <summary>
        /// Gets the SolidWorks feature type name, such as RefSurface, CosmeticWeldBead, FeatSurfaceBodyFolder etc...
        /// </summary>
        /// <returns></returns>
        public string FeatureTypeName => GetFeatureTypeName();

        /// <summary>
        /// Gets the SolidWorks feature name, such as Sketch1
        /// </summary>
        /// <returns></returns>
        public string FeatureName => BaseObject.Name;

        /// <summary>
        /// The specific feature for this feature, if any.
        /// NOTE: This is a COM object. Set all instance variables of this to null once done if you set any
        /// </summary>
        public object SpecificFeature => mSpecificFeature?.UnsafeObject;

        /// <summary>
        /// The feature data for this feature, if any.
        /// NOTE: This is a COM object. Set all instance variables of this to null once done if you set any
        /// </summary>
        public object FeatureData => mFeatureData?.UnsafeObject;


        #endregion  Public Properties

        #region Constructor

        /// <summary>
        /// Default constructor
        /// </summary>
        public ModelFeature(Feature model) : base(model)
        {
            // Get the specific feature
            mSpecificFeature = new SolidDnaObject<object>(model?.GetSpecificFeature2());

            // Get the definition
            mFeatureData = new SolidDnaObject<object>(model?.GetDefinition());
        }

        #endregion  Constructor

        #region Public Methods

        /// <summary>
        /// Sets the suppression state of this feature
        /// </summary>
        /// <remarks>SolidWorks does not allow suppressing features while a PropertyManager page is open.</remarks>
        /// <param name="state">Suppression state as defined in <see cref="ModelFeatureSuppressionState"/></param>
        /// <param name="configurationOption">Configuration option as defined in <see cref="ModelConfigurationOptions"/></param>
        /// <param name="configurationNames">Array of configuration names; valid only if configurationOption set to <see cref="ModelConfigurationOptions.SpecificConfiguration"/></param>
        /// <returns>True if operation was successful</returns>
        public bool SetSuppressionState(ModelFeatureSuppressionState state, ModelConfigurationOptions configurationOption, string[] configurationNames = null)
        {
            return BaseObject.SetSuppression2((int)state, (int)configurationOption, configurationNames);
        }

        /// <summary>
        /// Gets whether the feature in the specified configurations is suppressed
        /// </summary>
        /// <param name="configurationOption">Configuration option as defined in <see cref="ModelConfigurationOptions"/></param>
        /// <param name="configurationNames">Array of configuration names</param>
        /// <returns>Array of Booleans indicating the suppression states for the feature in the specified configurations</returns>
        public bool[] IsSuppressed(ModelConfigurationOptions configurationOption, string[] configurationNames = null)
        {
            return (bool[])BaseObject.IsSuppressed2((int)configurationOption, configurationNames);
        }

        #region Custom Properties

        /// <summary>
        /// Gets a custom property editor for this feature.
        /// Throws an error when the feature is not a cut list folder or the Weldment feature.
        /// 
        /// NOTE: Custom Property Editor must be disposed of once finished
        /// </summary>
        public CustomPropertyEditor GetCustomPropertyEditor()
        {
            if (FeatureTypeName == "CutListFolder" || FeatureTypeName == "Weldment")
                return new CustomPropertyEditor(UnsafeObject.CustomPropertyManager);

            throw new SolidDnaException(
                SolidDnaErrors.CreateError(
                    SolidDnaErrorTypeCode.SolidWorksModel,
                    SolidDnaErrorCode.SolidWorksModelFeatureGetCustomPropertyEditor,
                    Localization.GetString("SolidWorksModelFeatureGetCustomPropertyEditor")));
        }

        /// <summary>
        /// Sets a custom property to the given value.
        /// Only works for Cut List Folders and the Weldment feature.
        /// </summary>
        /// <param name="name">The name of the property</param>
        /// <param name="value">The value of the property</param>
        public void SetCustomProperty(string name, string value)
        {
            // Get the custom property editor
            using (var editor = GetCustomPropertyEditor())
            {
                // Set the property
                editor.SetCustomProperty(name, value);
            }
        }

        /// <summary>
        /// Gets a custom property by the given name. 
        /// Only works for Cut List Folders and the Weldment feature.
        /// </summary>
        /// <param name="name">The name of the custom property</param>
        ///<param name="resolved">True to get the resolved value of the property, false to get the actual text</param>
        /// <returns></returns>
        public string GetCustomProperty(string name, bool resolved = false)
        {
            // Get the custom property editor
            using (var editor = GetCustomPropertyEditor())
            {
                // Get the property
                return editor.GetCustomProperty(name, resolve: resolved);
            }
        }

        /// <summary>
        /// Gets all of the custom properties in this feature.
        /// Only works for Cut List Folders and the Weldment feature.
        /// </summary>
        /// <param name="action">The custom properties list to be worked on inside the action. NOTE: Do not store references to them outside of this action</param>
        /// <returns></returns>
        public void CustomProperties(Action<List<CustomProperty>> action)
        {
            // Get the custom property editor
            using (var editor = GetCustomPropertyEditor())
            {
                // Get the properties
                var properties = editor.GetCustomProperties();

                // Let the action use them
                action(properties);
            }
        }

        #endregion  Custom Properties

        #endregion  Public Methods

        #region Protected Helpers

        /// <summary>
        /// Gets the SolidWorks feature type name, such as RefSurface, CosmeticWeldBead, FeatSurfaceBodyFolder etc...
        /// </summary>
        /// <returns></returns>
        protected string GetFeatureTypeName()
        {
            // TODO: Handle Intant3D feature, then call GetTypeName instead of 2
            return BaseObject.GetTypeName2();
        }

        #endregion  Protected Helpers

        #region ToString

        /// <summary>
        /// Returns a user-friendly string with feature properties.
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return $"Name: {FeatureName}. Type: {FeatureTypeName}";
        }

        #endregion  ToString

        #region Dispose

        /// <summary>
        /// Disposing
        /// </summary>
        public override void Dispose()
        {
            // Clean up feature and data
            mSpecificFeature?.Dispose();
            mSpecificFeature = null;

            mFeatureData?.Dispose();
            mFeatureData = null;

            base.Dispose();
        }

        #endregion  Dispose
    }
}
