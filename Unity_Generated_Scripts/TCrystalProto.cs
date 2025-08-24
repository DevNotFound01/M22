// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TCrystalProto : IMessage<TCrystalProto>
    {
        private static readonly MessageParser<TCrystalProto> _parser = new MessageParser<TCrystalProto>(() => new TCrystalProto());
        
        public static MessageParser<TCrystalProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TCrystalProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint process_level_;
        public uint ProcessLevel
        {
            get { return process_level_; }
            set { process_level_ = value; }
        }

        private uint clarity_type_;
        public uint ClarityType
        {
            get { return clarity_type_; }
            set { clarity_type_ = value; }
        }

        private uint clarity_level_;
        public uint ClarityLevel
        {
            get { return clarity_level_; }
            set { clarity_level_ = value; }
        }

        private readonly Google.Protobuf.Collections.RepeatedField<TItemAttribute> applies_ = new Google.Protobuf.Collections.RepeatedField<TItemAttribute>();
        public Google.Protobuf.Collections.RepeatedField<TItemAttribute> Applies { get { return applies_; } }

        private uint required_fragments_;
        public uint RequiredFragments
        {
            get { return required_fragments_; }
            set { required_fragments_ = value; }
        }

        public TCrystalProto Clone() { return new TCrystalProto(this); }

        public TCrystalProto(TCrystalProto other) : this()
        {
            process_level_ = other.process_level_;
            clarity_type_ = other.clarity_type_;
            clarity_level_ = other.clarity_level_;
            applies_.Add(other.applies_);
            required_fragments_ = other.required_fragments_;
        }

        public override bool Equals(object other) { return Equals(other as TCrystalProto); }
        
        public bool Equals(TCrystalProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TCrystalProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
