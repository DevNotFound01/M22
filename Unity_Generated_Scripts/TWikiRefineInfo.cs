// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TWikiRefineInfo : IMessage<TWikiRefineInfo>
    {
        private static readonly MessageParser<TWikiRefineInfo> _parser = new MessageParser<TWikiRefineInfo>(() => new TWikiRefineInfo());
        
        public static MessageParser<TWikiRefineInfo> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TWikiRefineInfo() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TRefineMaterial> materials_ = new Google.Protobuf.Collections.RepeatedField<TRefineMaterial>();
        public Google.Protobuf.Collections.RepeatedField<TRefineMaterial> Materials { get { return materials_; } }

        private uint mat_count_;
        public uint MatCount
        {
            get { return mat_count_; }
            set { mat_count_ = value; }
        }

        private int price_;
        public int Price
        {
            get { return price_; }
            set { price_ = value; }
        }

        public TWikiRefineInfo Clone() { return new TWikiRefineInfo(this); }

        public TWikiRefineInfo(TWikiRefineInfo other) : this()
        {
            materials_.Add(other.materials_);
            mat_count_ = other.mat_count_;
            price_ = other.price_;
        }

        public override bool Equals(object other) { return Equals(other as TWikiRefineInfo); }
        
        public bool Equals(TWikiRefineInfo other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TWikiRefineInfo other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
