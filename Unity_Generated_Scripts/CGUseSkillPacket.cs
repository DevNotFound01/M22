// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGUseSkillPacket : IMessage<CGUseSkillPacket>
    {
        private static readonly MessageParser<CGUseSkillPacket> _parser = new MessageParser<CGUseSkillPacket>(() => new CGUseSkillPacket());
        
        public static MessageParser<CGUseSkillPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGUseSkillPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vnum_;
        public uint Vnum
        {
            get { return vnum_; }
            set { vnum_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public CGUseSkillPacket Clone() { return new CGUseSkillPacket(this); }

        public CGUseSkillPacket(CGUseSkillPacket other) : this()
        {
            vnum_ = other.vnum_;
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as CGUseSkillPacket); }
        
        public bool Equals(CGUseSkillPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGUseSkillPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
